using System.Diagnostics;
using System.Runtime.Loader;
using Xunit;

namespace MtaServer.TestTools;

public class MtaServerHost : IDisposable
{
    public static MtaServerHost Server { get; } = new MtaServerHost();

    private readonly Process process;
    private bool disposed;

    private MtaServerHost(string filepath = "..\\..\\..\\..\\MtaServer\\MTA Server.exe")
    {
        var startInfo = new ProcessStartInfo()
        {
            FileName = filepath,
            Arguments = "-t -u",
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        this.process = Process.Start(startInfo)!;

        AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        AssemblyLoadContext.Default.Unloading += OnUnloading;
    }

    ~MtaServerHost()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;

        AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
        AssemblyLoadContext.Default.Unloading -= OnUnloading;

        KillIfRunning();

        try
        {
            this.process?.Dispose();
        }
        catch
        {
        }

        GC.SuppressFinalize(this);
    }

    private void OnProcessExit(object? sender, EventArgs e)
    {
        KillIfRunning();
    }

    private void OnUnloading(AssemblyLoadContext ctx)
    {
        KillIfRunning();
    }

    private void KillIfRunning()
    {
        try
        {
            if (this.process == null)
                return;

            if (this.process.HasExited)
                return;

            try
            {
                this.process.Kill(true);
            }
            catch
            {
            }
            this.process.WaitForExit(2000);
        }
        catch
        {
        }
    }

    public async Task StartResourceAsync(string name)
    {
        this.process.StandardInput.WriteLine($"start {name}");
        await WaitForLine($"start: Resource '{name}' started");
    }

    public async Task StopResourceAsync(string name)
    {
        this.process.StandardInput.WriteLine($"stop {name}"); ;
        await WaitForLine($"Stopping {name}");
    }

    public string ReadToEnd()
    {
        return this.process.StandardOutput.ReadToEnd();
    }

    public async Task WaitForLine(string text)
    {
        var content = "";
        while (!content.Contains(text))
        {
            content += await this.process.StandardOutput.ReadLineAsync();
            content += "\n";
        }
    }

    public async Task RunTestAsync(string name)
    {
        this.process.StandardInput.WriteLine($"run-test {name}");
        await WaitForLine($"run-test {name}");

        var content = "";
        while (!content.EndsWith($"{name} FINISH\n"))
        {
            content += await this.process.StandardOutput.ReadLineAsync();
            content += "\n";
        }

        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var splits = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Assert.True(splits.Length >= 3);

            var datetime = splits[0];
            var testName = splits[1];
            var type = splits[2];

            var commandPrefixLength = datetime.Length + testName.Length + type.Length + 3;
            var argument = line.Length <= commandPrefixLength ? "" : line.Substring(commandPrefixLength, line.Length - commandPrefixLength);

            Assert.Equal(name, testName);

            if (type == "RESULT")
            {
                var testResponse = System.Text.Json.JsonSerializer.Deserialize<MtaJson<TestResponse>>(argument, new System.Text.Json.JsonSerializerOptions() { PropertyNameCaseInsensitive = true })?.First();
                Assert.NotNull(testResponse);

                if (testResponse!.Status == "fail")
                {
                    Assert.Fail($"Test '{testName}' failed: {testResponse.Details}");
                }
            }
        }
    }

    public async Task<IEnumerable<string>> GetResourceTestsAsync()
    {
        this.process.StandardInput.WriteLine("get-tests");
        await WaitForLine("get-tests");

        var content = "";
        while (!content.EndsWith("get-tests FINISH\n"))
        {
            content += await this.process.StandardOutput.ReadLineAsync();
            content += "\n";
        }

        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var splits = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Assert.True(splits.Length >= 3);

            var datetime = splits[0];
            var commandName = splits[1];
            var type = splits[2];

            var commandPrefixLength = datetime.Length + commandName.Length + type.Length + 3;
            var argument = line.Length <= commandPrefixLength ? "" : line.Substring(commandPrefixLength, line.Length - commandPrefixLength);

            Assert.Equal("get-tests", commandName);

            if (type == "RESULT")
            {
                var response = System.Text.Json.JsonSerializer.Deserialize<MtaJson<GetTestsResponse>>(argument, new System.Text.Json.JsonSerializerOptions() { PropertyNameCaseInsensitive = true })?.First();
                Assert.NotNull(response);

                return response.Tests;
            }
        }

        throw new Exception("Failed to get resource tests");
    }
}

public class MtaJson<T>() : List<T>;
public record TestResponse(string Status, string Test, string Details);
public record GetTestsResponse(IEnumerable<string> Tests);
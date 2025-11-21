using Xunit.Abstractions;
using Xunit.Sdk;

namespace MtaServer.TestTools.Discovery;

public class MtaResourceTestDiscoverer(IMessageSink diagnosticMessageSink) : IXunitTestCaseDiscoverer
{
    public IEnumerable<IXunitTestCase> Discover(
        ITestFrameworkDiscoveryOptions discoveryOptions,
        ITestMethod testMethod,
        IAttributeInfo factAttribute)
    {
        var resource = factAttribute.GetNamedArgument<string>("ResourceName");

        var cancellationToken = new CancellationTokenSource(5000);

        var server = MtaServerHost.Server;

        server.StartResourceAsync(resource).Wait(cancellationToken.Token);

        var getNamesTask = server.GetResourceTestsAsync();
        getNamesTask.Wait(cancellationToken.Token);
        var names = getNamesTask.Result;

        foreach (var o in names)
        {
            var subName = o?.ToString() ?? "<unknown>";

            yield return new MtaResourceTestCase(
                diagnosticMessageSink,
                TestMethodDisplay.Method,
                discoveryOptions.MethodDisplayOptionsOrDefault(),
                testMethod,
                subName);
        }

        server.StopResourceAsync(resource).Wait(cancellationToken.Token);
    }
}

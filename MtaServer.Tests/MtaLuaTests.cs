using MtaServer.TestTools;
using MtaServer.TestTools.Discovery;

namespace MtaServer.Tests;

public class MtaLuaTests
{
    [MtaResourceTests("sample-test-resource")]
    public async Task SampleTestResource(string test)
    {
        var server = MtaServerHost.Server;

        await server.StartResourceAsync("sample-test-resource");

        await server.RunTestAsync(test);

        await server.StopResourceAsync("sample-test-resource");
    }
}

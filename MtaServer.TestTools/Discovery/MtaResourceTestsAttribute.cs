using Xunit;
using Xunit.Sdk;

namespace MtaServer.TestTools.Discovery;

[XunitTestCaseDiscoverer("MtaServer.TestTools.Discovery.MtaResourceTestDiscoverer", "MtaServer.TestTools")]
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class MtaResourceTestsAttribute(string resourceName) : FactAttribute
{
    public string ResourceName { get; } = resourceName;
}

using Xunit.Abstractions;
using Xunit.Sdk;

namespace MtaServer.TestTools.Discovery;

[Serializable]
public class MtaResourceTestCase : XunitTestCase
{
    private string subTestName;

    // used by deserializer
    public MtaResourceTestCase() { }

    public MtaResourceTestCase(IMessageSink diagnosticMessageSink,
                         TestMethodDisplay defaultMethodDisplay,
                         TestMethodDisplayOptions defaultMethodDisplayOptions,
                         ITestMethod testMethod,
                         string subTestName)
        : base(diagnosticMessageSink, defaultMethodDisplay, defaultMethodDisplayOptions, testMethod, [subTestName])
    {
        this.subTestName = subTestName;
    }

    public override void Serialize(IXunitSerializationInfo data)
    {
        base.Serialize(data);
        data.AddValue(nameof(subTestName), subTestName);
    }

    public override void Deserialize(IXunitSerializationInfo data)
    {
        base.Deserialize(data);
        subTestName = data.GetValue<string>(nameof(subTestName));
    }

    public override Task<RunSummary> RunAsync(IMessageSink diagnosticMessageSink, IMessageBus messageBus, object[] constructorArguments, ExceptionAggregator aggregator, CancellationTokenSource cancellationTokenSource)
    {
        return base.RunAsync(diagnosticMessageSink, messageBus, constructorArguments, aggregator, cancellationTokenSource);
    }
}
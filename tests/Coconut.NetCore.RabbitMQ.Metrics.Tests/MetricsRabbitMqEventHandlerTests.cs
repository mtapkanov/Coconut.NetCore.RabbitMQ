using Coconut.NetCore.RabbitMQ.Core.Events;
using Coconut.NetCore.RabbitMQ.Metrics.Metrics;

namespace Coconut.NetCore.RabbitMQ.Metrics.Tests;

public sealed class MetricsRabbitMqEventHandlerTests
{
    private static readonly Dictionary<string, object?> NoData = [];

    [Fact]
    public async Task AcknowledgedAndRejected_IncrementSeparateSeriesPerQueueAndExchange()
    {
        var metrics = new NumberOfProcessedRabbitMqMetrics();
        var handler = new MetricsRabbitMqEventHandler(metrics);
        var ct = TestContext.Current.CancellationToken;

        await handler.HandleAsync(new MessageAcknowledgedEvent("metrics-test-q", "metrics-test-ex", "rk-1", 1, false, NoData), ct);
        await handler.HandleAsync(new MessageAcknowledgedEvent("metrics-test-q", "metrics-test-ex", "rk-2", 2, false, NoData), ct);
        await handler.HandleAsync(new MessageRejectedEvent("metrics-test-q", "metrics-test-ex", "rk-1", 3, false, NoData, Requeued: true, Exception: null), ct);

        // Different routing keys land in the same series: the routing key is not a label.
        Assert.Equal(2, metrics.Series("metrics-test-q", "metrics-test-ex", success: true).Value);
        Assert.Equal(1, metrics.Series("metrics-test-q", "metrics-test-ex", success: false).Value);
    }
}

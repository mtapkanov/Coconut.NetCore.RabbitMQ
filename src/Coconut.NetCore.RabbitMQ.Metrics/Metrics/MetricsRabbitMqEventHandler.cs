using Coconut.NetCore.RabbitMQ.Core.Events;
using Coconut.NetCore.RabbitMQ.Core.Handlers;

namespace Coconut.NetCore.RabbitMQ.Metrics.Metrics;

internal sealed class MetricsRabbitMqEventHandler(NumberOfProcessedRabbitMqMetrics metrics) : IRabbitMqEventHandler
{
    public ValueTask HandleAsync(IRabbitMqEvent @event, CancellationToken cancellationToken)
    {
        switch (@event)
        {
            case MessageAcknowledgedEvent { Queue: var queue, Exchange: var exchange }:
                metrics.IncrementAcknowledged(queue, exchange);
                break;
            case MessageRejectedEvent { Queue: var queue, Exchange: var exchange }:
                metrics.IncrementRejected(queue, exchange);
                break;
        }

        return ValueTask.CompletedTask;
    }
}

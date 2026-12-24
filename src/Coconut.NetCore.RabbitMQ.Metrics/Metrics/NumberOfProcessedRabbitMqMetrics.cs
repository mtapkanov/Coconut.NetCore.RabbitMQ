using Prometheus;

namespace Coconut.NetCore.RabbitMQ.Metrics.Metrics;

internal sealed class NumberOfProcessedRabbitMqMetrics
{
    public const string Name = "app_rmq_messages_count_total";

    // Routing keys are deliberately not a label: they are often dynamic and would make cardinality unbounded.
    private readonly Counter _counter = Prometheus.Metrics
        .WithLabels(new Dictionary<string, string>
        {
            ["display"] = "RMQ messages",
            ["value_type"] = "integer",
            ["change_tracking_period"] = "pm"
        })
        .CreateCounter(Name, "Number of processed RabbitMQ messages.", labelNames: ["queue", "exchange", "result"]);

    public Counter.Child Series(string queue, string exchange, bool success) =>
        _counter.WithLabels(queue, exchange, success ? "success" : "failure");

    public void IncrementAcknowledged(string queue, string exchange) => Series(queue, exchange, success: true).Inc();

    public void IncrementRejected(string queue, string exchange) => Series(queue, exchange, success: false).Inc();
}

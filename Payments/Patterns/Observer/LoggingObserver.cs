using Microsoft.Extensions.Logging;

namespace Payments.Patterns.Observer;

public class LoggingObserver : IOrderObserver
{
    private readonly ILogger<LoggingObserver> _logger;

    public LoggingObserver(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<LoggingObserver>();
    }

    public void Update(OrderStatusNotification notification)
    {
        _logger.LogInformation("Order {OrderId} status changed from {OldStatus} to {NewStatus} at {Timestamp}",
            notification.OrderId, notification.OldStatus, notification.NewStatus, notification.Timestamp);
    }
}


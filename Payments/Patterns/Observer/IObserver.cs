namespace Payments.Patterns.Observer;

public interface IOrderObserver
{
    void Update(OrderStatusNotification notification);
}

public class OrderStatusNotification
{
    public string OrderId { get; set; } = string.Empty;
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}


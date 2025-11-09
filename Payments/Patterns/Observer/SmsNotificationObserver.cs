namespace Payments.Patterns.Observer;

public class SmsNotificationObserver : IOrderObserver
{
    private readonly string _phoneNumber;

    public SmsNotificationObserver(string phoneNumber)
    {
        _phoneNumber = phoneNumber;
    }

    public void Update(OrderStatusNotification notification)
    {
        Console.WriteLine($"[SMS] Sending SMS to {_phoneNumber}: Order {notification.OrderId} status changed from {notification.OldStatus} to {notification.NewStatus}");
        // In a real application, this would send an actual SMS
    }
}


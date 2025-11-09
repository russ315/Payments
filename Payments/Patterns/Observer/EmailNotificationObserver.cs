namespace Payments.Patterns.Observer;

public class EmailNotificationObserver : IOrderObserver
{
    private readonly string _email;

    public EmailNotificationObserver(string email)
    {
        _email = email;
    }

    public void Update(OrderStatusNotification notification)
    {
        Console.WriteLine($"[EMAIL] Sending email to {_email}: Order {notification.OrderId} status changed from {notification.OldStatus} to {notification.NewStatus}");
        // In a real application, this would send an actual email
    }
}


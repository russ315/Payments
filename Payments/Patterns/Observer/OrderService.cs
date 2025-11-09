using Payments.Models;

namespace Payments.Patterns.Observer;

public class OrderService : IOrderSubject
{
    private readonly List<IOrderObserver> _observers = new();
    private Order? _order;

    public void Attach(IOrderObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(OrderStatusNotification notification)
    {
        foreach (var observer in _observers)
        {
            observer.Update(notification);
        }
    }

    public void UpdateOrderStatus(Order order, string newStatus)
    {
        var oldStatus = order.Status;
        order.Status = newStatus;
        _order = order;

        var notification = new OrderStatusNotification
        {
            OrderId = order.OrderId,
            OldStatus = oldStatus,
            NewStatus = newStatus
        };

        Notify(notification);
    }
}


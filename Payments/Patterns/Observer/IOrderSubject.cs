namespace Payments.Patterns.Observer;

public interface IOrderSubject
{
    void Attach(IOrderObserver observer);
    void Detach(IOrderObserver observer);
    void Notify(OrderStatusNotification notification);
}


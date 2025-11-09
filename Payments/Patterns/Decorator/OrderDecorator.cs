namespace Payments.Patterns.Decorator;

public abstract class OrderDecorator : IOrder
{
    protected IOrder _order;

    protected OrderDecorator(IOrder order)
    {
        _order = order;
    }

    public virtual decimal GetTotal()
    {
        return _order.GetTotal();
    }

    public virtual string GetDescription()
    {
        return _order.GetDescription();
    }
}


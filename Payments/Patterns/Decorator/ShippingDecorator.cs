namespace Payments.Patterns.Decorator;

public class ShippingDecorator : OrderDecorator
{
    private readonly decimal _shippingCost;

    public ShippingDecorator(IOrder order, decimal shippingCost) : base(order)
    {
        _shippingCost = shippingCost;
    }

    public override decimal GetTotal()
    {
        return _order.GetTotal() + _shippingCost;
    }

    public override string GetDescription()
    {
        return $"{_order.GetDescription()}, Shipping: ${_shippingCost:F2}";
    }
}


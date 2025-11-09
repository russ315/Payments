namespace Payments.Patterns.Decorator;

public class DiscountDecorator : OrderDecorator
{
    private readonly decimal _discountAmount;
    private readonly string _discountCode;

    public DiscountDecorator(IOrder order, decimal discountAmount, string discountCode) : base(order)
    {
        _discountAmount = discountAmount;
        _discountCode = discountCode;
    }

    public override decimal GetTotal()
    {
        var baseTotal = _order.GetTotal();
        return Math.Max(0, baseTotal - _discountAmount);
    }

    public override string GetDescription()
    {
        return $"{_order.GetDescription()}, Discount ({_discountCode}): -${_discountAmount:F2}";
    }
}


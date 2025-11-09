namespace Payments.Patterns.Decorator;

public class TaxDecorator : OrderDecorator
{
    private readonly decimal _taxRate;

    public TaxDecorator(IOrder order, decimal taxRate) : base(order)
    {
        _taxRate = taxRate;
    }

    public override decimal GetTotal()
    {
        var baseTotal = _order.GetTotal();
        var tax = baseTotal * _taxRate;
        return baseTotal + tax;
    }

    public override string GetDescription()
    {
        var tax = _order.GetTotal() * _taxRate;
        return $"{_order.GetDescription()}, Tax ({_taxRate:P}): ${tax:F2}";
    }
}


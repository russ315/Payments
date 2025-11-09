namespace Payments.Patterns.Decorator;

public class BaseOrder : IOrder
{
    private readonly decimal _subtotal;

    public BaseOrder(decimal subtotal)
    {
        _subtotal = subtotal;
    }

    public decimal GetTotal()
    {
        return _subtotal;
    }

    public string GetDescription()
    {
        return $"Base Order: ${_subtotal:F2}";
    }
}


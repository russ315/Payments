namespace Payments.Patterns.Decorator;

public interface IOrder
{
    decimal GetTotal();
    string GetDescription();
}


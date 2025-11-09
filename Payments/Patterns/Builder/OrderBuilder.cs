using Payments.Models;

namespace Payments.Patterns.Builder;

public class OrderBuilder
{
    private Order _order = new();

    public OrderBuilder WithOrderId(string orderId)
    {
        _order.OrderId = orderId;
        return this;
    }

    public OrderBuilder WithCustomerId(string customerId)
    {
        _order.CustomerId = customerId;
        return this;
    }

    public OrderBuilder AddItem(string productId, string productName, int quantity, decimal price)
    {
        _order.Items.Add(new OrderItem
        {
            ProductId = productId,
            ProductName = productName,
            Quantity = quantity,
            Price = price
        });
        return this;
    }

    public OrderBuilder WithShippingAddress(string address)
    {
        _order.ShippingAddress = address;
        return this;
    }

    public OrderBuilder CalculateSubtotal()
    {
        _order.Subtotal = _order.Items.Sum(item => item.Price * item.Quantity);
        return this;
    }

    public OrderBuilder WithStatus(string status)
    {
        _order.Status = status;
        return this;
    }

    public Order Build()
    {
        _order.OrderDate = DateTime.UtcNow;
        if (_order.Subtotal == 0)
        {
            CalculateSubtotal();
        }
        _order.Total = _order.Subtotal;
        return _order;
    }

    public void Reset()
    {
        _order = new Order();
    }
}


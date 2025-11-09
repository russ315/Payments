namespace Payments.Models;

public class CreateOrderRequest
{
    public string CustomerId { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "creditcard";
    public List<OrderItemRequest> Items { get; set; } = new();
    public bool ApplyTax { get; set; } = true;
    public decimal TaxRate { get; set; } = 0.10m;
    public bool ApplyShipping { get; set; } = true;
    public decimal ShippingCost { get; set; } = 15.00m;
    public bool ApplyDiscount { get; set; } = false;
    public decimal DiscountAmount { get; set; } = 0m;
    public string DiscountCode { get; set; } = string.Empty;
    public Dictionary<string, string> PaymentDetails { get; set; } = new();
}

public class OrderItemRequest
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal Price { get; set; } = 0m;
}


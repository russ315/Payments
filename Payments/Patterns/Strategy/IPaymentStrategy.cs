namespace Payments.Patterns.Strategy;

public interface IPaymentStrategy
{
    PaymentResult ProcessPayment(decimal amount, Dictionary<string, string> paymentDetails);
    string GetStrategyName();
    decimal CalculateFee(decimal amount);
}

public class PaymentResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}


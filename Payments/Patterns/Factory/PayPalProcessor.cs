namespace Payments.Patterns.Factory;

public class PayPalProcessor : IPaymentProcessor
{
    public string ProcessPayment(decimal amount, string transactionId)
    {
        return $"PayPal payment of ${amount:F2} processed successfully. Transaction ID: {transactionId}";
    }

    public string GetProcessorName()
    {
        return "PayPal";
    }
}


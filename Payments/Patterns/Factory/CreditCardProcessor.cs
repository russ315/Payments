namespace Payments.Patterns.Factory;

public class CreditCardProcessor : IPaymentProcessor
{
    public string ProcessPayment(decimal amount, string transactionId)
    {
        return $"Credit Card payment of ${amount:F2} processed successfully. Transaction ID: {transactionId}";
    }

    public string GetProcessorName()
    {
        return "Credit Card";
    }
}


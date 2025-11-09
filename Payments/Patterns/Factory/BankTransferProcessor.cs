namespace Payments.Patterns.Factory;

public class BankTransferProcessor : IPaymentProcessor
{
    public string ProcessPayment(decimal amount, string transactionId)
    {
        return $"Bank Transfer of ${amount:F2} initiated successfully. Transaction ID: {transactionId}";
    }

    public string GetProcessorName()
    {
        return "Bank Transfer";
    }
}


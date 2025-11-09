namespace Payments.Patterns.Factory;

public interface IPaymentProcessor
{
    string ProcessPayment(decimal amount, string transactionId);
    string GetProcessorName();
}


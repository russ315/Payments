namespace Payments.Patterns.Factory;

public abstract class PaymentProcessorFactory
{
    public abstract IPaymentProcessor CreateProcessor();

    public string ProcessPayment(decimal amount, string transactionId)
    {
        var processor = CreateProcessor();
        return processor.ProcessPayment(amount, transactionId);
    }
}

public class CreditCardProcessorFactory : PaymentProcessorFactory
{
    public override IPaymentProcessor CreateProcessor()
    {
        return new CreditCardProcessor();
    }
}

public class PayPalProcessorFactory : PaymentProcessorFactory
{
    public override IPaymentProcessor CreateProcessor()
    {
        return new PayPalProcessor();
    }
}

public class BankTransferProcessorFactory : PaymentProcessorFactory
{
    public override IPaymentProcessor CreateProcessor()
    {
        return new BankTransferProcessor();
    }
}


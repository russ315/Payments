namespace Payments.Patterns.Strategy;

public class CreditCardStrategy : IPaymentStrategy
{
    public PaymentResult ProcessPayment(decimal amount, Dictionary<string, string> paymentDetails)
    {
        var fee = CalculateFee(amount);
        var transactionId = Guid.NewGuid().ToString();

        // Simulate validation
        if (!paymentDetails.ContainsKey("cardNumber") || string.IsNullOrEmpty(paymentDetails["cardNumber"]))
        {
            return new PaymentResult
            {
                Success = false,
                Message = "Invalid card number"
            };
        }

        return new PaymentResult
        {
            Success = true,
            Message = $"Credit card payment processed. Amount: ${amount:F2}, Fee: ${fee:F2}",
            TransactionId = transactionId,
            Fee = fee
        };
    }

    public string GetStrategyName()
    {
        return "Credit Card";
    }

    public decimal CalculateFee(decimal amount)
    {
        // 2.5% processing fee
        return amount * 0.025m;
    }
}


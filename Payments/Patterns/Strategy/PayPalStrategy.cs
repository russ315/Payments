namespace Payments.Patterns.Strategy;

public class PayPalStrategy : IPaymentStrategy
{
    public PaymentResult ProcessPayment(decimal amount, Dictionary<string, string> paymentDetails)
    {
        var fee = CalculateFee(amount);
        var transactionId = Guid.NewGuid().ToString();

        if (!paymentDetails.ContainsKey("email") || string.IsNullOrEmpty(paymentDetails["email"]))
        {
            return new PaymentResult
            {
                Success = false,
                Message = "Invalid PayPal email"
            };
        }

        return new PaymentResult
        {
            Success = true,
            Message = $"PayPal payment processed. Amount: ${amount:F2}, Fee: ${fee:F2}",
            TransactionId = transactionId,
            Fee = fee
        };
    }

    public string GetStrategyName()
    {
        return "PayPal";
    }

    public decimal CalculateFee(decimal amount)
    {
        // 3% processing fee
        return amount * 0.03m;
    }
}


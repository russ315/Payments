namespace Payments.Patterns.Strategy;

public class BankTransferStrategy : IPaymentStrategy
{
    public PaymentResult ProcessPayment(decimal amount, Dictionary<string, string> paymentDetails)
    {
        var fee = CalculateFee(amount);
        var transactionId = Guid.NewGuid().ToString();

        if (!paymentDetails.ContainsKey("accountNumber") || string.IsNullOrEmpty(paymentDetails["accountNumber"]))
        {
            return new PaymentResult
            {
                Success = false,
                Message = "Invalid account number"
            };
        }

        return new PaymentResult
        {
            Success = true,
            Message = $"Bank transfer initiated. Amount: ${amount:F2}, Fee: ${fee:F2}",
            TransactionId = transactionId,
            Fee = fee
        };
    }

    public string GetStrategyName()
    {
        return "Bank Transfer";
    }

    public decimal CalculateFee(decimal amount)
    {
        // Fixed $5 fee
        return 5.00m;
    }
}


using Payments.Models;
using Payments.Patterns.Strategy;
using Payments.Patterns.Factory;
using Payments.Patterns.Decorator;
using Payments.Patterns.Observer;
using Payments.Patterns.Builder;

namespace Payments.Patterns.Facade;

public class PaymentFacade
{
    private readonly Dictionary<string, IPaymentStrategy> _paymentStrategies;
    private readonly Dictionary<string, PaymentProcessorFactory> _processorFactories;
    private readonly OrderService _orderService;

    public PaymentFacade(OrderService orderService)
    {
        _orderService = orderService;
        
        _paymentStrategies = new Dictionary<string, IPaymentStrategy>
        {
            { "creditcard", new CreditCardStrategy() },
            { "paypal", new PayPalStrategy() },
            { "banktransfer", new BankTransferStrategy() }
        };

        _processorFactories = new Dictionary<string, PaymentProcessorFactory>
        {
            { "creditcard", new CreditCardProcessorFactory() },
            { "paypal", new PayPalProcessorFactory() },
            { "banktransfer", new BankTransferProcessorFactory() }
        };
    }

    public PaymentProcessingResult ProcessOrderPayment(
        Order order,
        string paymentMethod,
        Dictionary<string, string> paymentDetails)
    {
        if (!_paymentStrategies.TryGetValue(paymentMethod.ToLower(), out var strategy))
        {
            return new PaymentProcessingResult
            {
                Success = false,
                Message = $"Unsupported payment method: {paymentMethod}"
            };
        }

        var paymentResult = strategy.ProcessPayment(order.Total, paymentDetails);

        if (!paymentResult.Success)
        {
            return new PaymentProcessingResult
            {
                Success = false,
                Message = paymentResult.Message
            };
        }

        if (_processorFactories.TryGetValue(paymentMethod.ToLower(), out var factory))
        {
            var processor = factory.CreateProcessor();
            var processorMessage = processor.ProcessPayment(order.Total, paymentResult.TransactionId);
            Console.WriteLine($"[FACTORY] {processorMessage}");
        }

        IOrder decoratedOrder = new BaseOrder(order.Subtotal);
        decoratedOrder = new TaxDecorator(decoratedOrder, 0.10m); // 10% tax
        decoratedOrder = new ShippingDecorator(decoratedOrder, 15.00m); // $15 shipping
        decoratedOrder = new DiscountDecorator(decoratedOrder, 10.00m, "WELCOME10"); // $10 discount

        var finalTotal = decoratedOrder.GetTotal() + paymentResult.Fee;
        var description = decoratedOrder.GetDescription();

        _orderService.UpdateOrderStatus(order, "Paid");

        return new PaymentProcessingResult
        {
            Success = true,
            Message = $"Payment processed successfully using {strategy.GetStrategyName()}",
            TransactionId = paymentResult.TransactionId,
            FinalTotal = finalTotal,
            ProcessingFee = paymentResult.Fee,
            OrderDescription = description
        };
    }

    public PaymentProcessingResult ProcessOrderPaymentWithDecorators(
        Order order,
        string paymentMethod,
        Dictionary<string, string> paymentDetails,
        decimal taxRate,
        decimal shippingCost,
        decimal discountAmount,
        string discountCode)
    {
        if (!_paymentStrategies.TryGetValue(paymentMethod.ToLower(), out var strategy))
        {
            return new PaymentProcessingResult
            {
                Success = false,
                Message = $"Unsupported payment method: {paymentMethod}"
            };
        }

        var paymentResult = strategy.ProcessPayment(order.Subtotal, paymentDetails);

        if (!paymentResult.Success)
        {
            return new PaymentProcessingResult
            {
                Success = false,
                Message = paymentResult.Message
            };
        }

        if (_processorFactories.TryGetValue(paymentMethod.ToLower(), out var factory))
        {
            var processor = factory.CreateProcessor();
            var processorMessage = processor.ProcessPayment(order.Subtotal, paymentResult.TransactionId);
            Console.WriteLine($"[FACTORY] {processorMessage}");
        }

        IOrder decoratedOrder = new BaseOrder(order.Subtotal);
        
        if (taxRate > 0)
        {
            decoratedOrder = new TaxDecorator(decoratedOrder, taxRate);
        }
        
        if (shippingCost > 0)
        {
            decoratedOrder = new ShippingDecorator(decoratedOrder, shippingCost);
        }
        
        if (discountAmount > 0)
        {
            decoratedOrder = new DiscountDecorator(decoratedOrder, discountAmount, discountCode);
        }

        var finalTotal = decoratedOrder.GetTotal() + paymentResult.Fee;
        var description = decoratedOrder.GetDescription();

        _orderService.UpdateOrderStatus(order, "Paid");

        return new PaymentProcessingResult
        {
            Success = true,
            Message = $"Payment processed successfully using {strategy.GetStrategyName()}",
            TransactionId = paymentResult.TransactionId,
            FinalTotal = finalTotal,
            ProcessingFee = paymentResult.Fee,
            OrderDescription = description
        };
    }
}

public class PaymentProcessingResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public decimal FinalTotal { get; set; }
    public decimal ProcessingFee { get; set; }
    public string OrderDescription { get; set; } = string.Empty;
}


using Microsoft.AspNetCore.Mvc;
using Payments.Models;
using Payments.Patterns.Builder;
using Payments.Patterns.Facade;
using Payments.Patterns.Observer;
using Payments.Patterns.Strategy;
using Payments.Patterns.Factory;
using Payments.Patterns.Decorator;

namespace Payments.Controllers;
public class PaymentController : Controller
{
    private readonly PaymentFacade _paymentFacade;
    private readonly OrderService _orderService;
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(ILogger<PaymentController> logger, ILoggerFactory loggerFactory,OrderService orderService)
    {
        _logger = logger;
        _orderService = orderService;
        
        _orderService.Attach(new EmailNotificationObserver("customer@example.com"));
        _orderService.Attach(new SmsNotificationObserver("+1234567890"));
        _orderService.Attach(new LoggingObserver(loggerFactory));
        
        _paymentFacade = new PaymentFacade(_orderService);
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult ProcessPayment([FromBody] PaymentRequest request)
    {
        try
        {
            var orderBuilder = new OrderBuilder();
            var order = orderBuilder
                .WithOrderId(Guid.NewGuid().ToString())
                .WithCustomerId(request.CustomerId)
                .AddItem("PROD001", "Gaming Laptop", 1, 1299.99m)
                .AddItem("PROD002", "Wireless Mouse", 2, 29.99m)
                .WithShippingAddress(request.ShippingAddress)
                .WithStatus("Pending")
                .CalculateSubtotal()
                .Build();

            var result = _paymentFacade.ProcessOrderPayment(
                order,
                request.PaymentMethod,
                request.PaymentDetails
            );

            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = result.Message,
                    transactionId = result.TransactionId,
                    orderId = order.OrderId,
                    finalTotal = result.FinalTotal,
                    processingFee = result.ProcessingFee,
                    orderDescription = result.OrderDescription
                });
            }

            return BadRequest(new { success = false, message = result.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment");
            return StatusCode(500, new { success = false, message = "An error occurred processing the payment" });
        }
    }

    [HttpGet]
    public IActionResult CreateOrder()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateOrder([FromForm] CreateOrderRequest request)
    {
        try
        {
            var orderBuilder = new OrderBuilder();
            orderBuilder
                .WithOrderId(Guid.NewGuid().ToString())
                .WithCustomerId(request.CustomerId)
                .WithShippingAddress(request.ShippingAddress)
                .WithStatus("Pending");

            foreach (var item in request.Items)
            {
                orderBuilder.AddItem(item.ProductId, item.ProductName, item.Quantity, item.Price);
            }

            var order = orderBuilder
                .CalculateSubtotal()
                .Build();

            var paymentDetails = new Dictionary<string, string>();
            if (request.PaymentMethod.ToLower() == "creditcard")
            {
                paymentDetails["cardNumber"] = request.PaymentDetails.GetValueOrDefault("cardNumber", "");
            }
            else if (request.PaymentMethod.ToLower() == "paypal")
            {
                paymentDetails["email"] = request.PaymentDetails.GetValueOrDefault("email", "");
            }
            else if (request.PaymentMethod.ToLower() == "banktransfer")
            {
                paymentDetails["accountNumber"] = request.PaymentDetails.GetValueOrDefault("accountNumber", "");
            }

            var result = _paymentFacade.ProcessOrderPaymentWithDecorators(
                order,
                request.PaymentMethod,
                paymentDetails,
                request.ApplyTax ? request.TaxRate : 0m,
                request.ApplyShipping ? request.ShippingCost : 0m,
                request.ApplyDiscount ? request.DiscountAmount : 0m,
                request.DiscountCode
            );

            if (result.Success)
            {
                _orderService.UpdateOrderStatus(order, "Created");

                TempData["SuccessMessage"] = result.Message;
                TempData["OrderId"] = order.OrderId;
                TempData["TransactionId"] = result.TransactionId;
                TempData["FinalTotal"] = result.FinalTotal.ToString("F2");
                TempData["OrderDescription"] = result.OrderDescription;

                return RedirectToAction("OrderConfirmation", new { orderId = order.OrderId });
            }

            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction("CreateOrder");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            TempData["ErrorMessage"] = "An error occurred while creating the order. Please try again.";
            return RedirectToAction("CreateOrder");
        }
    }

    [HttpGet]
    public IActionResult OrderConfirmation(string orderId)
    {
        ViewBag.OrderId = orderId;
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        ViewBag.TransactionId = TempData["TransactionId"];
        ViewBag.FinalTotal = TempData["FinalTotal"];
        ViewBag.OrderDescription = TempData["OrderDescription"];
        return View();
    }

    [HttpGet]
    public IActionResult Demo()
    {
        var demos = new List<object>();

        var builder = new OrderBuilder();
        var demoOrder = builder
            .WithOrderId("DEMO-001")
            .WithCustomerId("CUST-123")
            .AddItem("PROD001", "Product 1", 2, 50.00m)
            .AddItem("PROD002", "Product 2", 1, 75.00m)
            .WithShippingAddress("123 Main St, City, State")
            .CalculateSubtotal()
            .Build();
        demos.Add(new { pattern = "Builder", description = "Order built using Builder Pattern", order = demoOrder });

        var creditCardFactory = new CreditCardProcessorFactory();
        var processor = creditCardFactory.CreateProcessor();
        var factoryResult = processor.ProcessPayment(100.00m, "TXN-001");
        demos.Add(new { pattern = "Factory Method", description = factoryResult });

        var strategies = new List<IPaymentStrategy>
        {
            new CreditCardStrategy(),
            new PayPalStrategy(),
            new BankTransferStrategy()
        };
        var strategyDemos = strategies.Select(s =>
        {
            var result = s.ProcessPayment(100.00m, new Dictionary<string, string> { { "test", "value" } });
            return new { strategy = s.GetStrategyName(), result = result.Message, fee = result.Fee };
        }).ToList();
        demos.Add(new { pattern = "Strategy", description = "Different payment strategies", strategies = strategyDemos });

        IOrder baseOrder = new BaseOrder(100.00m);
        IOrder withTax = new TaxDecorator(baseOrder, 0.10m);
        IOrder withShipping = new ShippingDecorator(withTax, 15.00m);
        IOrder withDiscount = new DiscountDecorator(withShipping, 10.00m, "SAVE10");
        demos.Add(new
        {
            pattern = "Decorator",
            description = "Order decorated with tax, shipping, and discount",
            baseTotal = baseOrder.GetTotal(),
            finalTotal = withDiscount.GetTotal(),
            breakdown = withDiscount.GetDescription()
        });

        var testOrder = new Order { OrderId = "OBS-001", Status = "Pending" };
        _orderService.UpdateOrderStatus(testOrder, "Processing");
        demos.Add(new { pattern = "Observer", description = "Order status change notified to all observers (check console/logs)" });

        var facadeOrder = new Order
        {
            OrderId = "FACADE-001",
            CustomerId = "CUST-456",
            Subtotal = 200.00m,
            Total = 200.00m,
            Status = "Pending"
        };
        var facadeResult = _paymentFacade.ProcessOrderPayment(
            facadeOrder,
            "creditcard",
            new Dictionary<string, string> { { "cardNumber", "1234567890123456" } }
        );
        demos.Add(new
        {
            pattern = "Facade",
            description = "Payment processing simplified through Facade",
            result = facadeResult.Message,
            transactionId = facadeResult.TransactionId
        });

        return View("Demo", demos);
    }
}

public class PaymentRequest
{
    public string CustomerId { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public Dictionary<string, string> PaymentDetails { get; set; } = new();
}


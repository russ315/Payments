# Design Patterns Implementation in Commerce Application

This document describes the 6 design patterns implemented in this Commerce/Payment processing application.

## Overview

The application demonstrates the following design patterns:
1. **Builder Pattern** - For constructing complex Order objects
2. **Factory Method / Abstract Factory** - For creating payment processors
3. **Strategy Pattern** - For different payment strategies
4. **Observer Pattern** - For order status notifications
5. **Decorator Pattern** - For adding features to orders (tax, shipping, discounts)
6. **Facade Pattern** - For simplifying the payment processing interface

## Pattern Details

### 1. Builder Pattern
**Location:** `Payments/Patterns/Builder/OrderBuilder.cs`

The Builder Pattern is used to construct complex `Order` objects step by step. This pattern is useful when creating orders with multiple optional parameters.

**Usage:**
```csharp
var order = new OrderBuilder()
    .WithOrderId("ORD-001")
    .WithCustomerId("CUST-123")
    .AddItem("PROD001", "Product 1", 2, 50.00m)
    .WithShippingAddress("123 Main St")
    .CalculateSubtotal()
    .Build();
```

**Benefits:**
- Provides a fluent interface for object construction
- Makes object creation more readable
- Allows for optional parameters without constructor overloads

### 2. Factory Method / Abstract Factory Pattern
**Location:** `Payments/Patterns/Factory/`

The Factory Pattern is used to create different types of payment processors without exposing the instantiation logic.

**Components:**
- `IPaymentProcessor` - Abstract interface
- `CreditCardProcessor`, `PayPalProcessor`, `BankTransferProcessor` - Concrete implementations
- `PaymentProcessorFactory` - Abstract factory
- `CreditCardProcessorFactory`, `PayPalProcessorFactory`, `BankTransferProcessorFactory` - Concrete factories

**Usage:**
```csharp
var factory = new CreditCardProcessorFactory();
var processor = factory.CreateProcessor();
var result = processor.ProcessPayment(100.00m, "TXN-001");
```

**Benefits:**
- Encapsulates object creation logic
- Makes it easy to add new payment processor types
- Provides a consistent interface for creating objects

### 3. Strategy Pattern
**Location:** `Payments/Patterns/Strategy/`

The Strategy Pattern allows the application to select a payment algorithm at runtime. Different payment methods (Credit Card, PayPal, Bank Transfer) are implemented as separate strategies.

**Components:**
- `IPaymentStrategy` - Strategy interface
- `CreditCardStrategy`, `PayPalStrategy`, `BankTransferStrategy` - Concrete strategies

**Usage:**
```csharp
IPaymentStrategy strategy = new CreditCardStrategy();
var result = strategy.ProcessPayment(100.00m, paymentDetails);
```

**Benefits:**
- Allows switching between payment methods at runtime
- Each payment method can have its own fee calculation logic
- Easy to add new payment methods without modifying existing code

### 4. Observer Pattern
**Location:** `Payments/Patterns/Observer/`

The Observer Pattern is used to notify multiple observers when an order's status changes. This allows for decoupled notification systems (Email, SMS, Logging).

**Components:**
- `IOrderObserver` - Observer interface
- `IOrderSubject` - Subject interface
- `OrderService` - Subject implementation
- `EmailNotificationObserver`, `SmsNotificationObserver`, `LoggingObserver` - Concrete observers

**Usage:**
```csharp
var orderService = new OrderService();
orderService.Attach(new EmailNotificationObserver("customer@example.com"));
orderService.Attach(new SmsNotificationObserver("+1234567890"));
orderService.UpdateOrderStatus(order, "Paid"); // All observers are notified
```

**Benefits:**
- Decouples the subject from its observers
- Allows multiple notification channels without tight coupling
- Easy to add or remove observers dynamically

### 5. Decorator Pattern
**Location:** `Payments/Patterns/Decorator/`

The Decorator Pattern is used to add features (tax, shipping, discounts) to orders dynamically without modifying the base order class.

**Components:**
- `IOrder` - Component interface
- `BaseOrder` - Concrete component
- `OrderDecorator` - Abstract decorator
- `TaxDecorator`, `ShippingDecorator`, `DiscountDecorator` - Concrete decorators

**Usage:**
```csharp
IOrder order = new BaseOrder(100.00m);
order = new TaxDecorator(order, 0.10m);        // Add 10% tax
order = new ShippingDecorator(order, 15.00m); // Add $15 shipping
order = new DiscountDecorator(order, 10.00m, "SAVE10"); // Apply $10 discount
decimal total = order.GetTotal();
```

**Benefits:**
- Allows adding features dynamically
- Provides flexibility in combining features
- Follows the Open/Closed Principle

### 6. Facade Pattern
**Location:** `Payments/Patterns/Facade/PaymentFacade.cs`

The Facade Pattern provides a simplified interface to the complex payment processing subsystem. It coordinates multiple patterns (Strategy, Factory, Decorator, Observer) behind a single interface.
**Usage:**
```csharp
var facade = new PaymentFacade(orderService);
var result = facade.ProcessOrderPayment(order, "creditcard", paymentDetails);
```

**Benefits:**
- Simplifies the interface for clients
- Hides the complexity of the subsystem
- Provides a single entry point for payment processing
- Coordinates multiple patterns seamlessly

## Integration

All patterns are integrated in the `PaymentController` and work together:

1. **Builder Pattern** creates the order
2. **Facade Pattern** coordinates the payment processing
3. **Strategy Pattern** selects the payment method
4. **Factory Pattern** creates the appropriate processor
5. **Decorator Pattern** calculates final totals with fees
6. **Observer Pattern** notifies about status changes
![Alt text](diagram.png)


## Testing the Patterns

1. Navigate to `/Payment` to see the payment processing interface
2. Navigate to `/Payment/Demo` to see demonstrations of all patterns
3. Use the payment form to process a test payment and see all patterns in action

## File Structure

```
Payments/
├── Models/
│   └── Order.cs
├── Patterns/
│   ├── Builder/
│   │   └── OrderBuilder.cs
│   ├── Factory/
│   │   ├── IPaymentProcessor.cs
│   │   ├── CreditCardProcessor.cs
│   │   ├── PayPalProcessor.cs
│   │   ├── BankTransferProcessor.cs
│   │   └── PaymentProcessorFactory.cs
│   ├── Strategy/
│   │   ├── IPaymentStrategy.cs
│   │   ├── CreditCardStrategy.cs
│   │   ├── PayPalStrategy.cs
│   │   └── BankTransferStrategy.cs
│   ├── Observer/
│   │   ├── IObserver.cs
│   │   ├── IOrderSubject.cs
│   │   ├── OrderService.cs
│   │   ├── EmailNotificationObserver.cs
│   │   ├── SmsNotificationObserver.cs
│   │   └── LoggingObserver.cs
│   ├── Decorator/
│   │   ├── IOrder.cs
│   │   ├── BaseOrder.cs
│   │   ├── OrderDecorator.cs
│   │   ├── TaxDecorator.cs
│   │   ├── ShippingDecorator.cs
│   │   └── DiscountDecorator.cs
│   └── Facade/
│       └── PaymentFacade.cs
└── Controllers/
    └── PaymentController.cs
```


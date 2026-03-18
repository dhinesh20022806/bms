---
name: best-practice-dot-net
description: Write clean, modern, and highly accessible HTML & JSX code, using semantically correct elements and attributes
---

## Writing Clean and Maintainable Code in .NET

### Skill Overview

Writing clean and maintainable code in .NET means producing software that is:

- Easy to read
- Easy to modify
- Easy to test
- Easy to scale
- Easy for new developers to understand

This skill requires mastery of:

- C# language features
- .NET architecture patterns
- SOLID principles
- Dependency Injection
- Testing
- Logging and observability
- Proper project organization

---

# 1. Follow SOLID Principles

### Single Responsibility Principle

A class should have **only one reason to change**.

Bad example:

```csharp
public class OrderService
{
    public void SaveOrder(Order order) { }
    public void SendEmail(Order order) { }
    public void GenerateInvoice(Order order) { }
}
```

Better:

```csharp
public class OrderRepository
{
    public void Save(Order order) { }
}

public class EmailService
{
    public void SendOrderConfirmation(Order order) { }
}

public class InvoiceService
{
    public void Generate(Order order) { }
}
```

---

### Open Closed Principle

Code should be **open for extension but closed for modification**.

Use interfaces and polymorphism.

```csharp
public interface IPaymentProcessor
{
    void Process(decimal amount);
}
```

```csharp
public class CreditCardProcessor : IPaymentProcessor
{
    public void Process(decimal amount) { }
}
```

```csharp
public class PaypalProcessor : IPaymentProcessor
{
    public void Process(decimal amount) { }
}
```

---

# 2. Use Dependency Injection (DI)

Never manually instantiate dependencies.

Bad:

```csharp
var service = new EmailService();
```

Good:

```csharp
public class OrderService
{
    private readonly IEmailService _emailService;

    public OrderService(IEmailService emailService)
    {
        _emailService = emailService;
    }
}
```

Register services:

```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
```

Benefits:

- Testable
- Replaceable
- Decoupled

---

# 3. Use Proper Project Structure

A maintainable .NET solution should follow layered architecture.

Example structure:

```
src/

Application/
    Services
    DTOs
    Interfaces

Domain/
    Entities
    ValueObjects
    Enums

Infrastructure/
    Repositories
    ExternalServices
    Persistence

Web/
    Controllers
    Views
    Middleware
    wwwroot
```

Benefits:

- Clear separation of concerns
- Easier scaling
- Easier testing

---

# 4. Keep Methods Small

A method should do **one thing only**.

Bad:

```csharp
public void ProcessOrder(Order order)
{
    Validate(order);
    Save(order);
    SendEmail(order);
    GenerateInvoice(order);
}
```

Better:

```csharp
public void ProcessOrder(Order order)
{
    ValidateOrder(order);
    PersistOrder(order);
    NotifyCustomer(order);
}
```

---

# 5. Write Meaningful Names

Names should clearly communicate intent.

Bad:

```
int x;
var d;
DoStuff();
```

Good:

```
int retryCount;
var customerOrder;
ProcessPayment();
```

Rules:

- Classes → Nouns
- Methods → Verbs
- Interfaces → Prefix with `I`

Example:

```
IUserRepository
UserService
CalculateTotal()
```

---

# 6. Avoid Static Classes for Business Logic

Static classes make code:

- Hard to test
- Hard to mock

Bad:

```csharp
public static class PaymentService
{
    public static void Process() { }
}
```

Better:

```csharp
public class PaymentService : IPaymentService
{
    public void Process() { }
}
```

---

# 7. Use Asynchronous Programming

Use async for I/O operations.

Bad:

```csharp
public string GetData()
{
    return httpClient.GetStringAsync(url).Result;
}
```

Good:

```csharp
public async Task<string> GetDataAsync()
{
    return await httpClient.GetStringAsync(url);
}
```

Avoid blocking threads.

---

# 8. Implement Logging

Use structured logging.

```csharp
public class OrderService
{
    private readonly ILogger<OrderService> _logger;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public void Process(Order order)
    {
        _logger.LogInformation("Processing order {OrderId}", order.Id);
    }
}
```

Never log:

- passwords
- secrets
- tokens

---

# 9. Use DTOs for API Contracts

Never expose domain entities directly.

Bad:

```csharp
public IActionResult GetUser()
{
    return Ok(userEntity);
}
```

Better:

```csharp
public class UserDto
{
    public string Name { get; set; }
}
```

---

# 10. Validate Inputs

Always validate external data.

Example using FluentValidation:

```csharp
public class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
```

Never trust:

- API input
- query params
- form data

---

# 11. Write Unit Tests

Every important business rule should be tested.

Example:

```csharp
public class OrderServiceTests
{
    [Fact]
    public void Should_Calculate_Total_Correctly()
    {
        var service = new OrderService();
        var result = service.CalculateTotal(10, 5);

        Assert.Equal(15, result);
    }
}
```

Testing tools:

- xUnit
- NUnit
- Moq
- FluentAssertions

---

# 12. Avoid God Classes

If a class exceeds **300-400 lines**, split it.

Signs of a God class:

- many responsibilities
- many dependencies
- hard to test

Break it into smaller services.

---

# 13. Use Middleware for Cross Cutting Concerns

Examples:

- logging
- authentication
- rate limiting
- error handling

Example:

```csharp
app.UseMiddleware<ExceptionMiddleware>();
```

---

# 14. Handle Exceptions Properly

Bad:

```csharp
catch(Exception ex)
{
}
```

Good:

```csharp
catch(Exception ex)
{
    _logger.LogError(ex, "Failed to process order");
    throw;
}
```

Never swallow exceptions silently.

---

# 15. Use Configuration Correctly

Use strongly typed settings.

```csharp
public class EmailSettings
{
    public string Host { get; set; }
}
```

Register:

```csharp
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("Email"));
```

---

# 16. Use Code Formatting Tools

Recommended tools:

- dotnet format
- StyleCop
- ReSharper
- SonarQube

This ensures consistent code style.

---

# 17. Follow REST API Conventions

Controllers should be thin.

Bad:

```
Controller → business logic
```

Good:

```
Controller → Service → Repository
```

Example:

```csharp
[HttpPost]
public async Task<IActionResult> Create(CreateOrderRequest request)
{
    await _orderService.CreateAsync(request);
    return Ok();
}
```

---

# 18. Document Important Code

Use XML comments for public APIs.

```csharp
/// <summary>
/// Calculates order total including tax.
/// </summary>
public decimal CalculateTotal(decimal price, decimal tax)
{
    return price + tax;
}
```

---

# 19. Use Version Control Best Practices

Commit messages should be clear.

Bad:

```
fix
update
changes
```

Good:

```
Add order validation logic
Fix payment retry bug
Refactor order service
```

---

# 20. Continuously Refactor

Clean code is not written once.

Continuous improvement cycle:

```
Write → Test → Refactor → Improve
```

---

# Recommended Books

For deeper mastery:

- **Clean Code — Robert C. Martin**
- **Clean Architecture — Robert C. Martin**
- **Domain Driven Design — Eric Evans**
- **Refactoring — Martin Fowler**

---

# Summary

Clean .NET code should be:

- Modular
- Testable
- Observable
- Well structured
- Easy to extend
- Easy to understand

The goal is **not clever code**.

The goal is **readable code that survives years of change**.

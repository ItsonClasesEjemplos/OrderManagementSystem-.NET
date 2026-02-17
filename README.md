# ExampleOrders - .NET Version

Proyecto de ejemplo para pruebas unitarias con xUnit, Moq y FluentAssertions.

---

## 1. Requisitos

- .NET SDK 8.0+
- Visual Studio o VS Code

Verificar versión:

```bash
dotnet --version
```

---

## 2. Crear Proyecto

```bash
dotnet new sln
dotnet new classlib -n ExampleOrders
dotnet new xunit -n ExampleOrders.Tests
dotnet add ExampleOrders.Tests reference ExampleOrders
```

Instalar dependencias necesarias:

```bash
dotnet add ExampleOrders.Tests package Moq
dotnet add ExampleOrders.Tests package FluentAssertions
```

---

## 3. Estructura del Proyecto

```
ExampleOrders/
│
├── ExampleOrders/
│   Order.cs
│   Product.cs
│   OrderService.cs
│   IOrderRepository.cs
│
├── ExampleOrders.Tests/
│   OrderServiceTests.cs
│   ProductTests.cs
```

---

# 4. Test Básico con xUnit (Assert tradicional)

```csharp
using Xunit;

public class ProductTests
{
    [Fact]
    public void ShouldCalculateSubtotal()
    {
        var product = new Product("Laptop", 1000, 2);

        var subtotal = product.GetSubtotal();

        Assert.Equal(2000, subtotal);
    }
}
```

---

# 5. Usando FluentAssertions

FluentAssertions permite escribir pruebas más expresivas y legibles.

```csharp
using Xunit;
using FluentAssertions;

public class ProductTests
{
    [Fact]
    public void ShouldCalculateSubtotal()
    {
        var product = new Product("Laptop", 1000, 2);

        var subtotal = product.GetSubtotal();

        subtotal.Should().Be(2000);
    }
}
```

---

## Comparación

### xUnit tradicional:

```csharp
Assert.Equal(2000, subtotal);
```

### FluentAssertions:

```csharp
subtotal.Should().Be(2000);
```

FluentAssertions produce mensajes de error mucho más descriptivos.

---

# 6. Asserts comunes con FluentAssertions

```csharp
value.Should().Be(10);
value.Should().NotBe(5);

value.Should().BeTrue();
value.Should().BeFalse();

value.Should().BeNull();
value.Should().NotBeNull();

collection.Should().Contain(item);
collection.Should().HaveCount(3);

object1.Should().BeEquivalentTo(object2);
```

---

# 7. Validar Excepciones

## Con xUnit

```csharp
Assert.Throws<Exception>(() => service.ProcessOrder(order));
```

## Con FluentAssertions

```csharp
Action act = () => service.ProcessOrder(order);

act.Should().Throw<Exception>()
   .WithMessage("Database error");
```

---

# 8. Crear un Mock con Moq

```csharp
using Moq;
using Xunit;
using FluentAssertions;

public class OrderServiceTests
{
    [Fact]
    public void ShouldCallRepositorySave()
    {
        var mockRepo = new Mock<IOrderRepository>();

        mockRepo.Setup(r => r.Save(It.IsAny<Order>()))
                .Returns(1);

        var service = new OrderService(mockRepo.Object);
        var order = new Order();

        service.ProcessOrder(order);

        mockRepo.Verify(r => r.Save(It.IsAny<Order>()), Times.Once);
    }
}
```

---

# 9. Hacer que el Mock lance una excepción

```csharp
[Fact]
public void ShouldThrowIfRepositoryFails()
{
    var mockRepo = new Mock<IOrderRepository>();

    mockRepo.Setup(r => r.Save(It.IsAny<Order>()))
            .Throws(new Exception("Database error"));

    var service = new OrderService(mockRepo.Object);
    var order = new Order();

    Action act = () => service.ProcessOrder(order);

    act.Should()
       .Throw<Exception>()
       .WithMessage("Database error");
}
```

---

# 10. Ejecutar Pruebas

Desde consola:

```bash
dotnet test
```

Desde Visual Studio:

Test → Run All Tests

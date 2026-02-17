using OrderManagementSystem.Models;
using FluentAssertions;

namespace OrderManagementSystem.UnitTests;

public class Product_UnitTests
{
    [Fact(DisplayName = "Product_CreateProduct")]
    public void CreateProductValid()
    {
        //Act & Assert
        var act = () => new Product("1", "example", 10, 12);

        act.Should().NotThrow();
    }
}
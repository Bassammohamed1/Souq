using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class OrdersRepositoryMethodsIntegrationTests
{
    [Fact]
    public async Task GetAllOrders_IncludesUserAndOrderDetails()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedOrders(context);
        var sut = new OrdersRepository(context);

        // Act
        var result = (await sut.GetAllOrders()).ToList();

        // Assert
        var order = Assert.Single(result);
        Assert.Equal("buyer", order.User.UserName);
        Assert.Equal(2, Assert.Single(order.OrderDetails).Quantity);
    }

    [Fact]
    public async Task GetAllOrders_WithPaging_ReturnsRequestedPageAndIncludesDetails()
    {
        // Arrange
        await using var context = CreateContext();
        context.Users.AddRange(
            new AppUser { Id = "buyer-1", UserName = "one" },
            new AppUser { Id = "buyer-2", UserName = "two" });
        context.Orders.AddRange(
            new Order { ID = 1, UserID = "buyer-1", CreatedAt = DateTime.UtcNow },
            new Order { ID = 2, UserID = "buyer-2", CreatedAt = DateTime.UtcNow });
        context.OrderDetails.AddRange(
            new OrderDetails { ID = 1, OrderID = 1, ItemID = 7, ItemType = "Laptops", Quantity = 1, Price = 100 },
            new OrderDetails { ID = 2, OrderID = 2, ItemID = 8, ItemType = "TVs", Quantity = 2, Price = 200 });
        await context.SaveChangesAsync();
        var sut = new OrdersRepository(context);

        // Act
        var firstPage = (await sut.GetAllOrders(1, 1)).ToList();
        var secondPage = (await sut.GetAllOrders(2, 1)).ToList();

        // Assert
        var firstOrder = Assert.Single(firstPage);
        var secondOrder = Assert.Single(secondPage);
        Assert.NotEqual(firstOrder.ID, secondOrder.ID);
        Assert.NotNull(firstOrder.User);
        Assert.NotNull(firstOrder.OrderDetails);
        Assert.NotNull(secondOrder.User);
        Assert.NotNull(secondOrder.OrderDetails);
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase($"{nameof(OrdersRepositoryMethodsIntegrationTests)}-{Guid.NewGuid()}")
        .Options);

    private static async Task SeedOrders(AppDbContext context)
    {
        context.Users.Add(new AppUser { Id = "buyer-1", UserName = "buyer" });
        context.Orders.Add(new Order { ID = 1, UserID = "buyer-1", CreatedAt = DateTime.UtcNow });
        context.OrderDetails.Add(new OrderDetails
        {
            ID = 1,
            OrderID = 1,
            ItemID = 7,
            ItemType = "Laptops",
            Quantity = 2,
            Price = 100
        });
        await context.SaveChangesAsync();
    }
}

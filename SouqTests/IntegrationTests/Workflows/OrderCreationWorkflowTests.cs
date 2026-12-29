using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Workflows;

public class OrderCreationWorkflowTests
{
    [Fact]
    public async Task CreateOrder_PersistsPendingOrderAndItsLines()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(OrderCreationWorkflowTests)}-{Guid.NewGuid()}")
            .Options;
        await using var context = new AppDbContext(options);
        var unitOfWork = new UnitOfWork(context);
        var userService = A.Fake<IUsersService>();
        var serviceProvider = A.Fake<IServicesInstanceProvider>();
        var sut = new OrdersService(unitOfWork, userService, serviceProvider);
        var orderLines = new[]
        {
            new OrderDetails { ItemID = 5, ItemType = "Laptops", Price = 1250, Quantity = 2 },
            new OrderDetails { ItemID = 8, ItemType = "TVs", Price = 700, Quantity = 1 }
        };

        // Act
        var createdOrder = await sut.CreateOrder("customer-1", orderLines);

        // Assert
        Assert.NotNull(createdOrder);
        Assert.Equal(OrderStatus.Pending, createdOrder.Status);
        Assert.Equal("customer-1", createdOrder.UserID);
        Assert.Equal(createdOrder.ID, Assert.Single(await context.Orders.ToListAsync()).ID);
        var savedLines = await context.OrderDetails.OrderBy(line => line.ID).ToListAsync();
        Assert.Equal(2, savedLines.Count);
        Assert.All(savedLines, line => Assert.Equal(createdOrder.ID, line.OrderID));
        Assert.Equal(new[] { 2500d, 700d }, savedLines.Select(line => line.Price * line.Quantity));
    }
}

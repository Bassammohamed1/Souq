using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class OrdersRepositoryIntegrationTests
{
    [Fact]
    public async Task GetUserOrders_ReturnsOnlyThatUsersRequestedPage()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(OrdersRepositoryIntegrationTests)}-{Guid.NewGuid()}")
            .Options;
        await using var context = new AppDbContext(options);
        context.Users.AddRange(
            new AppUser { Id = "user-1", UserName = "one" },
            new AppUser { Id = "user-2", UserName = "two" });
        context.Orders.AddRange(
            new Order { ID = 1, UserID = "user-1", CreatedAt = DateTime.UtcNow },
            new Order { ID = 2, UserID = "user-1", CreatedAt = DateTime.UtcNow },
            new Order { ID = 3, UserID = "user-2", CreatedAt = DateTime.UtcNow });
        await context.SaveChangesAsync();
        var sut = new OrdersRepository(context);

        // Act
        var result = sut.GetUserOrders(2, 1, "user-1").ToList();

        // Assert
        var order = Assert.Single(result);
        Assert.Equal(2, order.ID);
        Assert.Equal("user-1", order.UserID);
    }
}

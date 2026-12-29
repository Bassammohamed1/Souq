using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Workflows;

public class CartToOrderWorkflowTests
{
    [Fact]
    public async Task AddingCartItemThenCreatingOrder_PersistsCartAndOrderAndReducesStock()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(CartToOrderWorkflowTests)}-{Guid.NewGuid()}")
            .Options;
        await using var context = new AppDbContext(options);
        var user = new AppUser { Id = "customer-1", UserName = "buyer" };
        context.Users.Add(user);
        context.Categories.Add(new Category { ID = 1, Name = "Computers" });
        context.Laptops.Add(CreateLaptop());
        await context.SaveChangesAsync();

        var unitOfWork = new UnitOfWork(context);
        var userService = A.Fake<IUsersService>();
        A.CallTo(() => userService.GetUserId()).Returns(user.Id);
        var serviceProvider = A.Fake<IServicesInstanceProvider>();
        var cartService = new CartService(unitOfWork, userService, serviceProvider);
        var ordersService = new OrdersService(unitOfWork, userService, serviceProvider);
        A.CallTo(() => serviceProvider.GetCartServiceInstance()).Returns(cartService);
        var initialStock = (await context.Laptops.SingleAsync()).Amount;

        // Act
        var cartCount = await cartService.Add(7, "Laptops", null);
        var order = await ordersService.GetUserCurrentOrderOrCreateIt(user.Id);

        // Assert
        Assert.Equal(1, cartCount);
        Assert.NotNull(order);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(user.Id, order.UserID);
        var cartLine = await context.CartDetails.SingleAsync();
        Assert.Equal(1, cartLine.Quantity);
        Assert.Equal(850, cartLine.Price);
        var orderLine = await context.OrderDetails.SingleAsync();
        Assert.Equal(order.ID, orderLine.OrderID);
        Assert.Equal(cartLine.ItemID, orderLine.ItemID);
        Assert.Equal(cartLine.Price, orderLine.Price);
        Assert.Equal(initialStock - 1, (await context.Laptops.SingleAsync()).Amount);
    }

    private static Laptop CreateLaptop() => new()
    {
        ID = 7,
        Name = "Work laptop",
        Price = 1000,
        NewPrice = 850,
        Amount = 4,
        CategoryId = 1,
        Color = "Black",
        RAM = 16,
        HardDiskSize = 512,
        CPU = "CPU",
        GPU = "GPU",
        OperatingSystem = "OS"
    };
}

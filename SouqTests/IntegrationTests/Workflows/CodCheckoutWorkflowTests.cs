using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using SouqTests.UnitTests.Services;
using Xunit;

namespace SouqTests.IntegrationTests.Workflows;

public class CodCheckoutWorkflowTests
{
    [Fact]
    public async Task CodCheckout_ConfirmsPendingOrderAndClearsCart()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(CodCheckoutWorkflowTests)}-{Guid.NewGuid()}")
            .Options;
        await using var context = new AppDbContext(options);
        var user = new AppUser { Id = "customer-1", UserName = "buyer", Email = "buyer@test.local" };
        context.Users.Add(user);
        context.Categories.Add(new Category { ID = 1, Name = "Computers" });
        context.Laptops.Add(new Laptop
        {
            ID = 7,
            Name = "Work laptop",
            Price = 1000,
            Amount = 4,
            CategoryId = 1,
            Color = "Black",
            RAM = 16,
            HardDiskSize = 512,
            CPU = "CPU",
            GPU = "GPU",
            OperatingSystem = "OS"
        });
        await context.SaveChangesAsync();

        var unitOfWork = new UnitOfWork(context);
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns(user.Id);
        var provider = A.Fake<IServicesInstanceProvider>();
        var cart = new CartService(unitOfWork, users, provider);
        var orders = new OrdersService(unitOfWork, users, provider);
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var emailSender = A.Fake<IEmailSender>();
        A.CallTo(() => provider.GetCartServiceInstance()).Returns(cart);
        A.CallTo(() => provider.GetOrdersServiceInstance()).Returns(orders);
        A.CallTo(() => userManager.FindByIdAsync(user.Id)).Returns(user);
        var payments = new PaymentsService(unitOfWork, users, emailSender, userManager, provider);

        await cart.Add(7, "Laptops", null);
        await orders.GetUserCurrentOrderOrCreateIt(user.Id);

        // Act
        var completedOrder = await payments.CODCheckout();

        // Assert
        var savedOrder = await context.Orders.Include(order => order.OrderDetails).SingleAsync();
        Assert.Equal(completedOrder.ID, savedOrder.ID);
        Assert.Equal(OrderStatus.Confirmed, savedOrder.Status);
        Assert.Equal("COD", savedOrder.PaymentMethod);
        Assert.Equal(1000, savedOrder.OrderDetails.Sum(line => line.Price * line.Quantity));
        Assert.Empty(await context.CartDetails.ToListAsync());
        A.CallTo(() => emailSender.SendEmailAsync(user.Email, "Order Confirmation", A<string>._))
            .MustHaveHappenedOnceExactly();
    }
}

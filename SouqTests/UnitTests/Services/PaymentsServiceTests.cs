using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class PaymentsServiceTests
{
    [Fact]
    public async Task GetUserCurrentOrderOrCreateIt_UsesCurrentUserAndDelegatesToOrdersService()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        var orders = A.Fake<IOrdersService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var expected = new Order { ID = 18, UserID = "u18" };
        A.CallTo(() => users.GetUserId()).Returns("u18");
        A.CallTo(() => provider.GetOrdersServiceInstance()).Returns(orders);
        A.CallTo(() => orders.GetUserCurrentOrderOrCreateIt("u18")).Returns(expected);
        var sut = new PaymentsService(unitOfWork, users, A.Fake<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), provider);

        // Act
        var result = await sut.GetUserCurrentOrderOrCreateIt();

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => users.GetUserId()).MustHaveHappenedOnceExactly();
        A.CallTo(() => orders.GetUserCurrentOrderOrCreateIt("u18")).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task CODCheckout_AppliesFixedDiscountAndCompletesOrder()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var provider = A.Fake<IServicesInstanceProvider>();
        var orders = A.Fake<IOrdersService>();
        var cart = A.Fake<ICartService>();
        var email = A.Fake<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender>();
        var order = new Order { ID = 8, PromoCodeDiscountType = "fixed", PromoCodeDiscountValue = 3, OrderDetails = new List<OrderDetails> { new() { Price = 10, Quantity = 2 } } };
        var appUser = new AppUser { Email = "buyer@test.local", UserName = "buyer" };
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => userManager.FindByIdAsync("u1")).Returns(appUser);
        A.CallTo(() => provider.GetOrdersServiceInstance()).Returns(orders);
        A.CallTo(() => provider.GetCartServiceInstance()).Returns(cart);
        A.CallTo(() => orders.GetUserCurrentOrder("u1")).Returns(order);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);

        var result = await new PaymentsService(unitOfWork, users, email, userManager, provider).CODCheckout();

        Assert.Equal(17, result.TotalPrice);
        A.CallTo(() => orders.SetOrderPaymentMethodAndStatus(8, "COD", 3)).MustHaveHappenedOnceExactly();
        A.CallTo(() => cart.EmptyCart()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task FaildOrder_SetsCanceledStatusAndCommits()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var orders = A.Fake<IOrdersService>();
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => provider.GetOrdersServiceInstance()).Returns(orders);
        A.CallTo(() => orders.GetUserCurrentOrder("u1")).Returns(new Order { ID = 12 });

        await new PaymentsService(unitOfWork, users, A.Fake<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), provider).FaildOrder("Stripe");

        A.CallTo(() => orders.SetOrderPaymentMethodAndStatus(12, "Stripe", 2)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }
}

using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class CartServiceTests
{
    [Fact]
    public async Task Add_WhenUserIsNotAuthenticated_ReturnsFailureWithoutSaving()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var userService = A.Fake<IUsersService>();
        var services = A.Fake<IServicesInstanceProvider>();
        var item = new Laptop { ID = 11, Name = "Laptop", Price = 1000, Amount = 2 };
        A.CallTo(() => unitOfWork.Laptops.GetById(item.ID)).Returns(item);
        A.CallTo(() => userService.GetUserId()).Returns(null);
        var sut = new CartService(unitOfWork, userService, services);

        // Act
        var result = await sut.Add(item.ID, "Laptops", null);

        // Assert
        Assert.Equal(-1, result);
        A.CallTo(() => unitOfWork.ShoppingCarts.Add(A<DomainLayer.Models.Cart_Orders.ShoppingCart>._)).MustNotHaveHappened();
        A.CallTo(() => unitOfWork.Commit()).MustNotHaveHappened();
    }

    [Fact]
    public async Task TotalItemsInCart_WhenNoAuthenticatedUser_ReturnsZero()
    {
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns(string.Empty);

        Assert.Equal(0, await new CartService(A.Fake<IUnitOfWork>(), users, A.Fake<IServicesInstanceProvider>()).TotalItemsInCart());
    }

    [Fact]
    public async Task TotalItemQuantityInCart_WhenNoAuthenticatedUser_ReturnsZero()
    {
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns(string.Empty);

        Assert.Equal(0, await new CartService(A.Fake<IUnitOfWork>(), users, A.Fake<IServicesInstanceProvider>()).TotalItemQuantityInCart(3, "TVs"));
    }

    [Fact]
    public async Task EmptyCart_WhenNoAuthenticatedUser_ThrowsInvalidOperationException()
    {
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns(string.Empty);

        await Assert.ThrowsAsync<InvalidOperationException>(() => new CartService(A.Fake<IUnitOfWork>(), users, A.Fake<IServicesInstanceProvider>()).EmptyCart());
    }

    [Fact]
    public async Task GetUserCart_WithExistingCartMapsTotalAndItems()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        var cart = new ShoppingCart { Id = 1, UserId = "u1", CartDetails = new List<CartDetails> { new() { ItemID = 1, ItemType = "Unknown", Quantity = 2 } } };
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => unitOfWork.ShoppingCarts.GetByPredicate(A<Expression<Func<ShoppingCart,bool>>>._, "CartDetails")).Returns(cart);
        var itemService = A.Fake<IItemsService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(itemService);
        A.CallTo(() => itemService.GetItem(1)).Returns(new Laptop { ID = 1, Name = "Laptop", Price = 100 });

        var result = await new CartService(unitOfWork, users, provider).GetUserCart();

        Assert.Single(result.Carts);
        Assert.Equal(0, result.TotalPrice);
    }

    [Fact]
    public async Task ApplyPromoCode_WhenPromoMissing_ReturnsInvalidResult()
    {
        var provider = A.Fake<IServicesInstanceProvider>();
        var offers = A.Fake<IOffersService>();
        A.CallTo(() => provider.GetOffersServiceInstance()).Returns(offers);
        A.CallTo(() => offers.IsPromoCodeExist("NONE")).Returns((Offer)null!);

        var result = await new CartService(A.Fake<IUnitOfWork>(), A.Fake<IUsersService>(), provider).ApplyPromoCode("NONE");

        Assert.False(result.Success);
    }
}

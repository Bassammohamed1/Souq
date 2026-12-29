using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetDashboardRelatedData_AggregatesUsersProductsAndDiscountedRevenue()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var itemRepository = A.Fake<IItemsRepository>();
        var ordersService = A.Fake<IOrdersService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var users = new[] { new AppUser { Id = "u1" }, new AppUser { Id = "u2" } }.AsQueryable();
        var orders = new[]
        {
            new Order { PromoCodeDiscountType = "fixed", PromoCodeDiscountValue = 5, OrderDetails = new List<OrderDetails> { new() { Price = 20, Quantity = 2 } } },
            new Order { PromoCodeDiscountType = "percent", PromoCodeDiscountValue = 10, OrderDetails = new List<OrderDetails> { new() { Price = 10, Quantity = 1 } } }
        };
        var products = new Item[] { new Laptop { ID = 1 }, new TV { ID = 2 } };
        A.CallTo(() => userManager.Users).Returns(users);
        A.CallTo(() => provider.GetOrdersServiceInstance()).Returns(ordersService);
        A.CallTo(() => ordersService.AllOrders()).Returns(orders);
        A.CallTo(() => unitOfWork.Items).Returns(itemRepository);
        A.CallTo(() => itemRepository.GetAll()).Returns(products);
        var sut = new DashboardService(unitOfWork, userManager, provider);

        // Act
        var result = await sut.GetDashboardRelatedData();

        // Assert
        Assert.Equal(2, result.UsersCount);
        Assert.Equal(2, result.ProductsCount);
        Assert.Equal(2, result.OrdersCount);
        Assert.Equal(44.0, result.TotalRevenue);
        A.CallTo(() => ordersService.AllOrders()).MustHaveHappenedOnceExactly();
    }
}

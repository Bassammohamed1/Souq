using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class OrdersServiceTests
{
    [Fact]
    public async Task AllOrders_WithPageMapsOrdersAndAppliesFixedDiscount()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        var order = new Order
        {
            ID = 15,
            User = new AppUser { UserName = "buyer" },
            CreatedAt = new DateTime(2026, 4, 3, 10, 0, 0),
            PaymentMethod = "COD",
            Status = OrderStatus.Pending,
            PromoCodeDiscountType = "fixed",
            PromoCodeDiscountValue = 4,
            OrderDetails = new List<OrderDetails> { new() { Price = 12, Quantity = 2 } }
        };
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.GetAllOrders()).Returns(new[] { order });
        A.CallTo(() => repository.GetAllOrders(2, 10)).Returns(new[] { order });
        var sut = new OrdersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.AllOrders(2);

        // Assert
        var mappedOrder = Assert.Single(result.Orders);
        Assert.Equal(2, result.CurrentPage);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(20, mappedOrder.TotalPrice);
        Assert.Equal("buyer", mappedOrder.UserName);
        Assert.Equal("COD", mappedOrder.PaymentMethod);
        A.CallTo(() => repository.GetAllOrders(2, 10)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task AllOrders_WithoutPage_ReturnsRepositoryOrders()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        var orders = new[] { new Order { ID = 1 } };
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.GetAllOrders()).Returns(orders);

        Assert.Equal(orders, await new OrdersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).AllOrders());
    }

    [Fact]
    public async Task SetOrderPaymentMethodAndStatus_UpdatesPendingOrder()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        var users = A.Fake<IUsersService>();
        var order = new Order { ID = 9, UserID = "u1", Status = OrderStatus.Pending };
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.GetByPredicate(A<Expression<Func<Order, bool>>>._)).Returns(order);
        var sut = new OrdersService(unitOfWork, users, A.Fake<IServicesInstanceProvider>());

        await sut.SetOrderPaymentMethodAndStatus(9, "COD", 3);

        Assert.Equal("COD", order.PaymentMethod);
        Assert.Equal((OrderStatus)3, order.Status);
    }

    [Fact]
    public async Task GetUserCurrentOrder_UsesUserIdAndRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        var expected = new Order { ID = 5 };
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.GetByPredicate(A<Expression<Func<Order, bool>>>._, "OrderDetails")).Returns(expected);

        Assert.Same(expected, await new OrdersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetUserCurrentOrder("u1"));
    }

    [Fact]
    public async Task GetUserCurrentOrderOrCreateIt_WhenExistingOrderExists_ReturnsIt()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        var expected = new Order { ID = 6, UserID = "u2", Status = OrderStatus.Pending };
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.GetByPredicate(A<Expression<Func<Order, bool>>>._, "OrderDetails")).Returns(expected);

        Assert.Same(expected, await new OrdersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetUserCurrentOrderOrCreateIt("u2"));
    }

    [Fact]
    public async Task UserOrders_MapsPagedUserOrders()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.GetUserOrders(1, int.MaxValue, "u1")).Returns(new[] { new Order { ID = 1, UserID = "u1", OrderDetails = new List<OrderDetails>(), User = new AppUser { UserName = "buyer" } } }.AsQueryable());
        A.CallTo(() => repository.GetUserOrders(1, 10, "u1")).Returns(new[] { new Order { ID = 1, UserID = "u1", OrderDetails = new List<OrderDetails>(), User = new AppUser { UserName = "buyer" } } }.AsQueryable());

        var result = new OrdersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).UserOrders(1, "u1");

        Assert.NotNull(result);
    }

    [Fact]
    public async Task CreateOrder_DelegatesCartLinesToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IOrdersRepository>();
        var expected = new Order { ID = 12, UserID = "u1" };
        A.CallTo(() => unitOfWork.Orders).Returns(repository);
        A.CallTo(() => repository.Add(A<Order>.That.Matches(o => o.UserID == "u1"))).Returns(expected);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        A.CallTo(() => unitOfWork.OrderDetails.Add(A<OrderDetails>._)).Returns(new OrderDetails());
        var sut = new OrdersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        var result = await sut.CreateOrder("u1", new[] { new OrderDetails { ItemID = 1, Quantity = 1 } });
        Assert.Equal("u1", result.UserID);
    }
}

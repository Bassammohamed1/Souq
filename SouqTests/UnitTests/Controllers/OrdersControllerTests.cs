using ApplicationLayer.DTOs;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using DomainLayer.Enums;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class OrdersControllerTests
{
    [Fact]
    public async Task Index_MapsServiceOrdersIntoViewModel()
    {
        // Arrange
        var ordersService = A.Fake<IOrdersService>();
        var order = new OrderDTO
        {
            Id = 42,
            UserName = "buyer",
            TotalPrice = 80,
            PaymentMethod = "COD",
            Status = OrderStatus.Pending,
            CreatedAt = "2026-01-01"
        };
        A.CallTo(() => ordersService.AllOrders(2)).Returns(new OrdersDTO
        {
            Orders = new[] { order },
            CurrentPage = 2,
            TotalPages = 4
        });
        var sut = new OrdersController(ordersService);

        // Act
        var result = await sut.Index(2);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<PresentationLayer.ViewModels.OrdersViewModel>(view.Model);
        Assert.Equal(2, model.CurrentPage);
        Assert.Equal(4, model.TotalPages);
        var viewOrder = Assert.Single(model.Orders);
        Assert.Equal(order.Id, viewOrder.Id);
        Assert.Equal(order.UserName, viewOrder.UserName);
        Assert.Equal(order.TotalPrice, viewOrder.TotalPrice);
        A.CallTo(() => ordersService.AllOrders(2)).MustHaveHappenedOnceExactly();
    }
}

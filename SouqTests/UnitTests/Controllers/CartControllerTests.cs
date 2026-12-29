using ApplicationLayer.Interfaces.ServicesInterfaces;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class CartControllerTests
{
    [Fact]
    public async Task AddItemToCart_ReturnsCountAndDelegatesToCartService()
    {
        // Arrange
        var cartService = A.Fake<ICartService>();
        var departmentService = A.Fake<IDepartmentsService>();
        A.CallTo(() => cartService.Add(12, "Laptops", 2)).Returns(3);
        var sut = new CartController(cartService, departmentService);

        // Act
        var result = await sut.AddItemToCart(12, "Laptops", 2);

        // Assert
        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(3, response.Value);
        A.CallTo(() => cartService.Add(12, "Laptops", 2)).MustHaveHappenedOnceExactly();
    }
}

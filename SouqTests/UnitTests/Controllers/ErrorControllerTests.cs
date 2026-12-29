using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class ErrorControllerTests
{
    [Fact]
    public void Index_ReturnsErrorView()
    {
        // Arrange
        var sut = new ErrorController();

        // Act
        var result = sut.Index();

        // Assert
        Assert.IsType<ViewResult>(result);
    }
}

using ApplicationLayer.Interfaces.ServicesInterfaces;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class DashboardControllerTests
{
    [Fact]
    public async Task Dashboard_DelegatesToDashboardServiceAndReturnsView()
    {
        // Arrange
        var dashboard = A.Fake<IDashboardService>();
        var sut = new DashboardController(dashboard);

        // Act
        var result = await sut.Dashboard();

        // Assert
        Assert.IsType<ViewResult>(result);
        A.CallTo(() => dashboard.GetDashboardRelatedData()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public void Analytics_ReturnsView()
    {
        // Arrange
        var dashboard = A.Fake<IDashboardService>();
        var sut = new DashboardController(dashboard);

        // Act
        var result = sut.Analytics();

        // Assert
        Assert.IsType<ViewResult>(result);
    }
}

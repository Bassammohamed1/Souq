using ApplicationLayer.DTOs;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using PresentationLayer.ViewModels.Identity;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class RolesControllerTests
{
    [Fact]
    public void Index_ReturnsView()
    {
        // Arrange
        var roles = A.Fake<IRolesService>();
        var sut = new RolesController(roles);

        // Act
        var result = sut.Index();

        // Assert
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsRedirectAndDelegatesWhenRoleIsCreated()
    {
        // Arrange
        var roles = A.Fake<IRolesService>();
        A.CallTo(() => roles.CreateRole(A<string>._)).Returns(new ApplicationLayer.Helpers.Result { Success = true });
        var sut = new RolesController(roles);
        var role = new RoleFormViewModel { Name = "Manager" };

        // Act
        var result = await sut.Create(role);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        A.CallTo(() => roles.CreateRole(role.Name)).MustHaveHappenedOnceExactly();
    }
}

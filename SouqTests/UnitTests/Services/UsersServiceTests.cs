using ApplicationLayer.DTOs;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class UsersServiceTests
{
    [Fact]
    public async Task Update_WhenUserExists_UpdatesProfileAndCommits()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var user = new AppUser { Id = "u42", UserName = "before", Email = "before@example.test", PhoneNumber = "100" };
        A.CallTo(() => userManager.FindByIdAsync(user.Id)).Returns(user);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new UsersService(unitOfWork, A.Fake<Microsoft.AspNetCore.Http.IHttpContextAccessor>(), userManager, IdentityTestManagerFactory.CreateRoleManager());

        // Act
        var result = await sut.Update(new SettingsDTO { UserID = user.Id, UserName = "after", Email = "after@example.test", PhoneNumber = "200" });

        // Assert
        Assert.True(result.Success);
        Assert.Equal("after", user.UserName);
        Assert.Equal("after@example.test", user.Email);
        Assert.Equal("200", user.PhoneNumber);
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetUser_WhenIdExists_ReturnsUser()
    {
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var expected = new AppUser { Id = "u7", UserName = "buyer" };
        A.CallTo(() => userManager.FindByIdAsync("u7")).Returns(expected);
        var sut = new UsersService(A.Fake<IUnitOfWork>(), A.Fake<Microsoft.AspNetCore.Http.IHttpContextAccessor>(), userManager, IdentityTestManagerFactory.CreateRoleManager());

        Assert.Same(expected, await sut.GetUser("u7"));
    }

    [Fact]
    public async Task Delete_WhenIdentityDeleteSucceeds_ReturnsSuccess()
    {
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var user = new AppUser { Id = "u8" };
        A.CallTo(() => userManager.DeleteAsync(user)).Returns(Microsoft.AspNetCore.Identity.IdentityResult.Success);
        var sut = new UsersService(A.Fake<IUnitOfWork>(), A.Fake<Microsoft.AspNetCore.Http.IHttpContextAccessor>(), userManager, IdentityTestManagerFactory.CreateRoleManager());

        Assert.True((await sut.Delete(user)).Success);
    }

    [Fact]
    public async Task ManageRoles_WhenUserMissing_ReturnsFailure()
    {
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        A.CallTo(() => userManager.FindByIdAsync("missing")).Returns((AppUser)null!);
        var sut = new UsersService(A.Fake<IUnitOfWork>(), A.Fake<Microsoft.AspNetCore.Http.IHttpContextAccessor>(), userManager, IdentityTestManagerFactory.CreateRoleManager());

        Assert.False((await sut.ManageRoles(new UserRolesDTO { ID = "missing", Roles = new List<RoleDTO>() })).Success);
    }

    [Fact]
    public void GetUserIdAndAllUsersAreCallerVisible()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var accessor = A.Fake<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        context.User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());
        A.CallTo(() => accessor.HttpContext).Returns(context);
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        A.CallTo(() => userManager.Users).Returns(new[] { new AppUser { Id = "u1", UserName = "buyer" } }.AsQueryable());
        var sut = new UsersService(unitOfWork, accessor, userManager, IdentityTestManagerFactory.CreateRoleManager());

        Assert.NotNull(sut.AllUsers(1));
        Assert.NotNull(sut.GetUsers());
    }

    [Fact]
    public async Task GetAllRolesWithUserSelectedRoles_ReturnsRoleSelections()
    {
        var userManager = IdentityTestManagerFactory.CreateUserManager();
        var roleManager = IdentityTestManagerFactory.CreateRoleManager();
        var user = new AppUser { Id = "u1", UserName = "buyer" };
        A.CallTo(() => userManager.FindByIdAsync("u1")).Returns(user);
        A.CallTo(() => roleManager.Roles).Returns(new[] { new IdentityRole("Admin") }.AsQueryable());
        A.CallTo(() => userManager.IsInRoleAsync(user, "Admin")).Returns(false);

        var result = await new UsersService(A.Fake<IUnitOfWork>(), A.Fake<Microsoft.AspNetCore.Http.IHttpContextAccessor>(), userManager, roleManager).GetAllRolesWithUserSelectedRoles("u1");

        Assert.Single(result.Roles);
    }
}

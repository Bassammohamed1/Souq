using ApplicationLayer.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class RolesServiceTests
{
    [Fact]
    public async Task CreateRole_WhenRoleAlreadyExists_ReturnsValidationFailureWithoutCreating()
    {
        // Arrange
        var roleManager = IdentityTestManagerFactory.CreateRoleManager();
        A.CallTo(() => roleManager.RoleExistsAsync("Admin")).Returns(true);
        var sut = new RolesService(roleManager);

        // Act
        var result = await sut.CreateRole("Admin");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Role Admin is already exist.", result.Error);
        A.CallTo(() => roleManager.CreateAsync(A<IdentityRole>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task CreateRole_WhenCreationSucceeds_ReturnsSuccess()
    {
        var roleManager = IdentityTestManagerFactory.CreateRoleManager();
        A.CallTo(() => roleManager.RoleExistsAsync("Admin")).Returns(false);
        A.CallTo(() => roleManager.CreateAsync(A<IdentityRole>.That.Matches(r => r.Name == "Admin"))).Returns(IdentityResult.Success);

        Assert.True((await new RolesService(roleManager).CreateRole("Admin")).Success);
    }

    [Fact]
    public void AllRoles_ReturnsRegisteredRoles()
    {
        var roleManager = IdentityTestManagerFactory.CreateRoleManager();
        A.CallTo(() => roleManager.Roles).Returns(new List<IdentityRole> { new("Admin") }.AsQueryable());

        Assert.Contains(new RolesService(roleManager).AllRoles(), r => r.Name == "Admin");
    }
}

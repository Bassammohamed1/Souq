using ApplicationLayer.Interfaces.ServicesInterfaces;
using DomainLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class DepartmentsControllerTests
{
    [Fact]
    public async Task Index_ReturnsDepartmentsViewAndLoadsDepartments()
    {
        // Arrange
        var departments = A.Fake<IDepartmentsService>();
        var sut = new DepartmentsController(departments);

        // Act
        var result = await sut.Index();

        // Assert
        Assert.IsType<ViewResult>(result);
        A.CallTo(() => departments.GetDepartments()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Add_Get_ReturnsViewAndLoadsDepartments()
    {
        var departments = A.Fake<IDepartmentsService>();
        var sut = new DepartmentsController(departments);
        var result = await sut.Add();
        Assert.IsType<ViewResult>(result);
        A.CallTo(() => departments.GetDepartments()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Add_Post_ValidDepartmentRedirectsAndDelegates()
    {
        var departments = A.Fake<IDepartmentsService>();
        var sut = new DepartmentsController(departments);
        var department = new Department { ID = 3, Name = "Electronics" };
        var result = await sut.Add(department);
        Assert.IsType<RedirectToActionResult>(result);
        A.CallTo(() => departments.Add(department)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Update_Get_FoundDepartmentReturnsView()
    {
        var departments = A.Fake<IDepartmentsService>();
        var department = new Department { ID = 3, Name = "Electronics" };
        A.CallTo(() => departments.GetDepartment(3)).Returns(department);
        var sut = new DepartmentsController(departments);
        var result = await sut.Update(3);
        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(department, view.Model);
    }

    [Fact]
    public async Task Update_Post_ValidDepartmentRedirectsAndDelegates()
    {
        var departments = A.Fake<IDepartmentsService>();
        var sut = new DepartmentsController(departments);
        var department = new Department { ID = 3, Name = "Electronics" };
        var result = await sut.Update(department);
        Assert.IsType<RedirectToActionResult>(result);
        A.CallTo(() => departments.Update(department)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_Get_FoundDepartmentReturnsView()
    {
        var departments = A.Fake<IDepartmentsService>();
        A.CallTo(() => departments.GetDepartment(3)).Returns(new Department { ID = 3, Name = "Electronics" });
        var sut = new DepartmentsController(departments);
        var result = await sut.Delete(3);
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Delete_Post_DelegatesAndRedirects()
    {
        var departments = A.Fake<IDepartmentsService>();
        var sut = new DepartmentsController(departments);
        var department = new Department { ID = 3, Name = "Electronics" };
        var result = await sut.Delete(department);
        Assert.IsType<RedirectToActionResult>(result);
        A.CallTo(() => departments.Delete(department)).MustHaveHappenedOnceExactly();
    }
}

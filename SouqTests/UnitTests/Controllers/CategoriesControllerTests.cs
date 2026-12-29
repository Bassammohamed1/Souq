using ApplicationLayer.DTOs;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using DomainLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class CategoriesControllerTests
{
    [Fact]
    public async Task Index_ReturnsViewAndDelegatesCategoryLookup()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        A.CallTo(() => categories.GetAllCategoriesForIndexPage(2)).Returns(new[]
        {
            new CategoryIndexDTO
            {
                Id = 4,
                Image = "category.png",
                Name = "Computers",
                Departments = new List<string> { "Electronics" },
                CurrentPage = 2,
                TotalPages = 11
            }
        });
        var sut = new CategoriesController(categories, departments);

        var result = Assert.IsType<ViewResult>(await sut.Index(2));
        var pagedCategories = Assert.IsType<X.PagedList.StaticPagedList<PresentationLayer.ViewModels.Categories.CategoryIndexVM>>(result.Model);
        var category = Assert.Single(pagedCategories);

        Assert.Equal(4, category.Id);
        Assert.Equal("Computers", category.Name);
        Assert.Equal(new[] { "Electronics" }, category.Departments);
        Assert.Equal(2, pagedCategories.PageNumber);
        A.CallTo(() => categories.GetAllCategoriesForIndexPage(2)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Add_Get_ReturnsViewAndLoadsSupportingData()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        A.CallTo(() => departments.GetDepartments()).Returns(Array.Empty<Department>());
        var sut = new CategoriesController(categories, departments);
        var result = await sut.Add();
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Add_Post_InvalidDataReturnsView()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        var sut = new CategoriesController(categories, departments);
        var data = new CategoryDTO();
        var result = await sut.Add(data);
        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(data, view.Model);
        A.CallTo(() => categories.Add(A<CategoryDTO>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task Update_Get_FoundCategoryReturnsView()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        A.CallTo(() => categories.GetCategorie(5)).Returns(new Category { ID = 5, Name = "Phones" });
        var sut = new CategoriesController(categories, departments);
        var result = await sut.Update(5);
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Update_Post_InvalidDataReturnsView()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        var sut = new CategoriesController(categories, departments);
        var data = new CategoryDTO();
        var result = await sut.Update(data);
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Delete_Get_FoundCategoryReturnsView()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        A.CallTo(() => categories.GetCategorie(5)).Returns(new Category { ID = 5, Name = "Phones" });
        var sut = new CategoriesController(categories, departments);
        var result = await sut.Delete(5);
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Delete_Post_DelegatesAndRedirects()
    {
        var categories = A.Fake<ICategoriesService>();
        var departments = A.Fake<IDepartmentsService>();
        var sut = new CategoriesController(categories, departments);
        var category = new Category { ID = 5, Name = "Phones" };
        var result = await sut.Delete(category);
        Assert.IsType<RedirectToActionResult>(result);
        A.CallTo(() => categories.Delete(category)).MustHaveHappenedOnceExactly();
    }
}

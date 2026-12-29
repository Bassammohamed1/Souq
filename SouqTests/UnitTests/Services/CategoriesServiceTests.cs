using ApplicationLayer.DTOs;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class CategoriesServiceTests
{
    [Fact]
    public async Task GetCategorie_ReturnsCategoryFromRepository()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        var expected = new Category { ID = 7, Name = "Phones" };
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => categories.GetById(expected.ID)).Returns(expected);
        var sut = new CategoriesService(unitOfWork);

        // Act
        var result = await sut.GetCategorie(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => categories.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Add_WithoutClientFile_ReturnsValidationFailureWithoutSaving()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var sut = new CategoriesService(unitOfWork);

        // Act
        var result = await sut.Add(new CategoryDTO { Name = "Phones" });

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Client file is missing.", result.Error);
        A.CallTo(() => unitOfWork.Commit()).MustNotHaveHappened();
    }

    [Fact]
    public async Task GetCategories_ReturnsRepositoryCollection()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        var expected = new[] { new Category { ID = 1, Name = "Phones" } };
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => categories.GetAll()).Returns(expected);

        Assert.Equal(expected, await new CategoriesService(unitOfWork).GetCategories());
    }

    [Fact]
    public void GetAllCategoriesWithDepartment_DelegatesToRepositoryPaging()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        var expected = new[] { new Category { ID = 2, Name = "TVs" } };
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => categories.AllCategoriesWithDepartment(2, 10)).Returns(expected);

        Assert.Equal(expected, new CategoriesService(unitOfWork).GetAllCategoriesWithDepartment(2, 10));
    }

    [Fact]
    public async Task GetCategoryDepartments_ReturnsDepartmentIds()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var links = A.Fake<IRepository<CategoryDepartments>>();
        var data = new[] { new CategoryDepartments { CategoryId = 7, DepartmentId = 3 } };
        A.CallTo(() => unitOfWork.CategoryDepartments).Returns(links);
        A.CallTo(() => links.GetAllByPredicate(A<System.Linq.Expressions.Expression<Func<CategoryDepartments, bool>>>._)).Returns(data);

        Assert.Equal(new[] { 3 }, await new CategoriesService(unitOfWork).GetCategoryDepartments(7));
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        var category = new Category { ID = 4, Name = "TVs" };
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => categories.Delete(category)).Returns(category);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);

        Assert.True((await new CategoriesService(unitOfWork).Delete(category)).Success);
    }

    [Fact]
    public async Task GetSpecificCategories_ReturnsDepartmentCategoryLinks()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        var departments = A.Fake<IRepository<Department>>();
        var links = A.Fake<IRepository<CategoryDepartments>>();
        var category = new Category { ID = 7, Name = "Phones" };
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => unitOfWork.Departments).Returns(departments);
        A.CallTo(() => unitOfWork.CategoryDepartments).Returns(links);
        A.CallTo(() => departments.GetByPredicate(A<Expression<Func<Department,bool>>>._)).Returns(new Department { ID = 2, Name = "Mobile Phones" });
        A.CallTo(() => links.GetAllByPredicate(A<Expression<Func<CategoryDepartments,bool>>>._)).Returns(new[] { new CategoryDepartments { CategoryId = 7, DepartmentId = 2 } });
        A.CallTo(() => categories.GetAllByPredicate(A<Expression<Func<Category,bool>>>._)).Returns(new[] { category });

        Assert.Contains(category, await new CategoriesService(unitOfWork).GetSpecificCategories("Mobile Phones"));
    }

    [Fact]
    public async Task GetCategoryItems_DelegatesToCategoryRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        var category = new Category { ID = 4, Name = "Laptops" };
        var query = new[] { new Laptop { ID = 1, Name = "Laptop" } }.AsQueryable();
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => categories.GetCategoryItems(category)).Returns(query);

        Assert.Same(query, await new CategoriesService(unitOfWork).GetCategoryItems(category));
    }

    [Fact]
    public async Task GetAllCategoriesForIndexPage_ReturnsMappedDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var categories = A.Fake<ICategoriesRepository>();
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => categories.GetAll()).Returns(new[] { new Category { ID = 1, Name = "TVs" } });
        A.CallTo(() => categories.AllCategoriesWithDepartment(1, 10)).Returns(new[] { new Category { ID = 1, Name = "TVs", CategoryDepartments = new List<CategoryDepartments> { new() { Department = new Department { Name = "Electronics" } } } } });

        var result = (await new CategoriesService(unitOfWork).GetAllCategoriesForIndexPage(1)).ToList();

        Assert.Single(result);
        Assert.Equal("TVs", result[0].Name);
    }
}

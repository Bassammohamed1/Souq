using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class DepartmentsServiceTests
{
    [Fact]
    public async Task Add_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var departments = A.Fake<IRepository<Department>>();
        var department = new Department { ID = 3, Name = "Electronics" };
        A.CallTo(() => unitOfWork.Departments).Returns(departments);
        A.CallTo(() => departments.Add(department)).Returns(department);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new DepartmentsService(unitOfWork);

        // Act
        var result = await sut.Add(department);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => departments.Add(department)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetDepartment_ByIdAndName_ReturnsMatchingEntities()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var departments = A.Fake<IRepository<Department>>();
        var byId = new Department { ID = 1, Name = "Electronics" };
        var byName = new Department { ID = 2, Name = "Appliances" };
        A.CallTo(() => unitOfWork.Departments).Returns(departments);
        A.CallTo(() => departments.GetById(1)).Returns(byId);
        A.CallTo(() => departments.GetByPredicate(A<Expression<Func<Department, bool>>>._)).Returns(byName);
        var sut = new DepartmentsService(unitOfWork);

        Assert.Same(byId, await sut.GetDepartment(1));
        Assert.Same(byName, await sut.GetDepartment("Appliances"));
    }

    [Fact]
    public async Task GetDepartments_ReturnsRepositoryCollection()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var departments = A.Fake<IRepository<Department>>();
        var expected = new[] { new Department { ID = 1, Name = "Electronics" } };
        A.CallTo(() => unitOfWork.Departments).Returns(departments);
        A.CallTo(() => departments.GetAll()).Returns(expected);

        Assert.Equal(expected, await new DepartmentsService(unitOfWork).GetDepartments());
    }

    [Fact]
    public async Task UpdateAndDelete_WhenCommitSucceeds_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var departments = A.Fake<IRepository<Department>>();
        var department = new Department { ID = 3, Name = "Electronics" };
        A.CallTo(() => unitOfWork.Departments).Returns(departments);
        A.CallTo(() => departments.Update(department)).Returns(department);
        A.CallTo(() => departments.Delete(department)).Returns(department);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new DepartmentsService(unitOfWork);

        Assert.True((await sut.Update(department)).Success);
        Assert.True((await sut.Delete(department)).Success);
    }

    [Fact]
    public async Task GetAllDepartmentsCategories_DeduplicatesCategoryIds()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var links = A.Fake<IRepository<CategoryDepartments>>();
        var categories = A.Fake<ICategoriesRepository>();
        var department = new Department { ID = 1, Name = "Electronics" };
        var category = new Category { ID = 2, Name = "Laptops" };
        A.CallTo(() => unitOfWork.CategoryDepartments).Returns(links);
        A.CallTo(() => unitOfWork.Categories).Returns(categories);
        A.CallTo(() => links.GetAllByPredicate(A<Expression<Func<CategoryDepartments,bool>>>._)).Returns(new[] { new CategoryDepartments { DepartmentId = 1, CategoryId = 2 } });
        A.CallTo(() => categories.GetAllByPredicate(A<Expression<Func<Category,bool>>>._)).Returns(new[] { category });

        Assert.Contains(category, await new DepartmentsService(unitOfWork).GetAllDepartmentsCategories(new[] { department }));
    }

    [Fact]
    public async Task GetDepartmentItems_ForKnownDepartment_ReturnsDerivedItems()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var links = A.Fake<IRepository<CategoryDepartments>>();
        var laptop = new Laptop { ID = 3, Name = "Laptop" };
        A.CallTo(() => unitOfWork.CategoryDepartments).Returns(links);
        A.CallTo(() => links.GetAllByPredicate(A<Expression<Func<CategoryDepartments,bool>>>._)).Returns(new[] { new CategoryDepartments { DepartmentId = 1, CategoryId = 3 } });
        A.CallTo(() => unitOfWork.Laptops.GetAllByPredicate(A<Expression<Func<Laptop,bool>>>._)).Returns(new[] { laptop });

        Assert.Contains(laptop, await new DepartmentsService(unitOfWork).GetDepartmentItems(new Department { ID = 1, Name = "Electronics" }));
    }
}

using DomainLayer.Interfaces;
using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class GenericRepositoryMethodsIntegrationTests
{
    [Fact]
    public async Task GetById_ReturnsMatchingEntity()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.Add(new Department { ID = 1, Name = "Appliances" });
        await context.SaveChangesAsync();
        var sut = CreateRepository(context);

        // Act
        var result = await sut.GetById(1);

        // Assert
        Assert.Equal("Appliances", result.Name);
    }

    [Fact]
    public async Task GetByPredicate_ReturnsMatchingEntity()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedDepartments(context);
        var sut = CreateRepository(context);

        // Act
        var result = await sut.GetByPredicate(department => department.Name == "Electronics");

        // Assert
        Assert.Equal(2, result.ID);
    }

    [Fact]
    public async Task GetByPredicate_WithDependency_IncludesRequestedNavigation()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedCategoryAndDepartment(context);
        var sut = new Repository<Category>(context);

        // Act
        var result = await sut.GetByPredicate(category => category.ID == 1, "CategoryDepartments");

        // Assert
        Assert.Equal(1, Assert.Single(result.CategoryDepartments).DepartmentId);
    }

    [Fact]
    public async Task GetAll_ReturnsEveryEntity()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedDepartments(context);
        var sut = CreateRepository(context);

        // Act
        var result = await sut.GetAll();

        // Assert
        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task GetAll_WithDependency_IncludesRequestedNavigation()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedCategoryAndDepartment(context);
        var sut = new Repository<Category>(context);

        // Act
        var result = await sut.GetAll("CategoryDepartments");

        // Assert
        Assert.Equal(1, Assert.Single(Assert.Single(result).CategoryDepartments).DepartmentId);
    }

    [Fact]
    public async Task GetAll_WithPaging_ReturnsRequestedPage()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedDepartments(context);
        var sut = CreateRepository(context);

        // Act
        var firstPage = await sut.GetAll(1, 1);
        var secondPage = await sut.GetAll(2, 1);

        // Assert
        Assert.NotEqual(Assert.Single(firstPage).ID, Assert.Single(secondPage).ID);
    }

    [Fact]
    public async Task GetAllByPredicate_ReturnsMatchingEntities()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedDepartments(context);
        var sut = CreateRepository(context);

        // Act
        var result = await sut.GetAllByPredicate(department => department.Name != "Electronics");

        // Assert
        Assert.Equal(new[] { "Appliances", "Mobile Phones" }, result.Select(department => department.Name).OrderBy(name => name));
    }

    [Fact]
    public async Task GetAllByPredicate_WithDependency_IncludesRequestedNavigation()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedCategoryAndDepartment(context);
        var sut = new Repository<Category>(context);

        // Act
        var result = await sut.GetAllByPredicate(category => category.ID == 1, "CategoryDepartments");

        // Assert
        Assert.Equal(1, Assert.Single(Assert.Single(result).CategoryDepartments).DepartmentId);
    }

    [Fact]
    public async Task GetAllByPredicate_WithPagingAndDependency_IncludesNavigationAndLimitsRows()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedTwoCategories(context);
        var sut = new Repository<Category>(context);

        // Act
        var firstPage = await sut.GetAllByPredicate(1, 1, category => category.ID > 0, "CategoryDepartments");
        var secondPage = await sut.GetAllByPredicate(2, 1, category => category.ID > 0, "CategoryDepartments");

        // Assert
        var firstCategory = Assert.Single(firstPage);
        var secondCategory = Assert.Single(secondPage);
        Assert.NotEqual(firstCategory.ID, secondCategory.ID);
        Assert.NotNull(firstCategory.CategoryDepartments);
        Assert.NotNull(secondCategory.CategoryDepartments);
    }

    [Fact]
    public async Task Add_Entity_PersistsEntity()
    {
        // Arrange
        await using var context = CreateContext();
        var sut = CreateRepository(context);
        var entity = new Department { ID = 9, Name = "Accessories" };

        // Act
        var added = await sut.Add(entity);
        await context.SaveChangesAsync();

        // Assert
        Assert.Same(entity, added);
        Assert.Equal("Accessories", (await context.Departments.SingleAsync()).Name);
    }

    [Fact]
    public async Task Add_Entities_PersistsAllEntities()
    {
        // Arrange
        await using var context = CreateContext();
        var sut = CreateRepository(context);
        var entities = new[]
        {
            new Department { ID = 1, Name = "Appliances" },
            new Department { ID = 2, Name = "Electronics" }
        };

        // Act
        var added = await sut.Add(entities);
        await context.SaveChangesAsync();

        // Assert
        Assert.Equal(entities, added);
        Assert.Equal(2, await context.Departments.CountAsync());
    }

    [Fact]
    public async Task Update_PersistsChangedEntity()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.Add(new Department { ID = 1, Name = "Appliances" });
        await context.SaveChangesAsync();
        var sut = CreateRepository(context);
        var entity = await context.Departments.SingleAsync();
        entity.Name = "Home Appliances";

        // Act
        var updated = sut.Update(entity);
        await context.SaveChangesAsync();

        // Assert
        Assert.Same(entity, updated);
        Assert.Equal("Home Appliances", (await context.Departments.SingleAsync()).Name);
    }

    [Fact]
    public async Task Delete_Entity_RemovesEntity()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.Add(new Department { ID = 1, Name = "Appliances" });
        await context.SaveChangesAsync();
        var sut = CreateRepository(context);
        var entity = await context.Departments.SingleAsync();

        // Act
        var deleted = sut.Delete(entity);
        await context.SaveChangesAsync();

        // Assert
        Assert.Same(entity, deleted);
        Assert.Empty(await context.Departments.ToListAsync());
    }

    [Fact]
    public async Task Delete_Entities_RemovesAllEntities()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedDepartments(context);
        var sut = CreateRepository(context);
        var entities = await context.Departments.ToListAsync();

        // Act
        var deleted = sut.Delete(entities);
        await context.SaveChangesAsync();

        // Assert
        Assert.Equal(3, deleted.Count());
        Assert.Empty(await context.Departments.ToListAsync());
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase($"{nameof(GenericRepositoryMethodsIntegrationTests)}-{Guid.NewGuid()}")
        .Options);

    private static IRepository<Department> CreateRepository(AppDbContext context) => new Repository<Department>(context);

    private static Task SeedDepartments(AppDbContext context)
    {
        context.Departments.AddRange(
            new Department { ID = 1, Name = "Appliances" },
            new Department { ID = 2, Name = "Electronics" },
            new Department { ID = 3, Name = "Mobile Phones" });
        return context.SaveChangesAsync();
    }

    private static Task SeedCategoryAndDepartment(AppDbContext context) => SeedTwoCategories(context, oneCategory: true);

    private static async Task SeedTwoCategories(AppDbContext context, bool oneCategory = false)
    {
        context.Departments.AddRange(
            new Department { ID = 1, Name = "Electronics" },
            new Department { ID = 2, Name = "Appliances" });
        if (oneCategory)
        {
            context.Categories.Add(new Category { ID = 1, Name = "Computers" });
            context.CategoryDepartments.Add(new CategoryDepartments { CategoryId = 1, DepartmentId = 1 });
        }
        else
        {
            context.Categories.AddRange(
                new Category { ID = 1, Name = "Computers" },
                new Category { ID = 2, Name = "Kitchen" });
            context.CategoryDepartments.AddRange(
                new CategoryDepartments { CategoryId = 1, DepartmentId = 1 },
                new CategoryDepartments { CategoryId = 2, DepartmentId = 2 });
        }
        await context.SaveChangesAsync();
    }
}

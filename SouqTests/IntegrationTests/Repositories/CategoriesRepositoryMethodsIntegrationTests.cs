using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class CategoriesRepositoryMethodsIntegrationTests
{
    [Fact]
    public async Task AllCategoriesWithDepartment_ReturnsOrderedPagedRowsWithDepartments()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.Add(new Department { ID = 1, Name = "Electronics" });
        context.Categories.AddRange(
            new Category { ID = 1, Name = "Phones" },
            new Category { ID = 2, Name = "Computers" });
        context.CategoryDepartments.AddRange(
            new CategoryDepartments { CategoryId = 1, DepartmentId = 1 },
            new CategoryDepartments { CategoryId = 2, DepartmentId = 1 });
        await context.SaveChangesAsync();
        var sut = new CategoriesRepository(context);

        // Act
        var result = sut.AllCategoriesWithDepartment(2, 1).ToList();

        // Assert
        var category = Assert.Single(result);
        Assert.Equal("Phones", category.Name);
        Assert.Equal("Electronics", Assert.Single(category.CategoryDepartments).Department.Name);
    }

    [Fact]
    public async Task GetCategoryItems_ReturnsItemsBelongingToCategory()
    {
        // Arrange
        await using var context = CreateContext();
        context.Categories.AddRange(
            new Category { ID = 1, Name = "Computers" },
            new Category { ID = 2, Name = "Appliances" });
        context.Laptops.AddRange(CreateLaptop(11, "Laptop", 1), CreateLaptop(12, "Other category", 2));
        await context.SaveChangesAsync();
        var sut = new CategoriesRepository(context);

        // Act
        var result = await sut.GetCategoryItems(new Category { ID = 1 });

        // Assert
        Assert.Equal("Laptop", Assert.Single(result).Name);
    }

    [Fact]
    public async Task AddCategory_PersistsCategoryAndDepartmentLinks()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.Add(new Department { ID = 1, Name = "Electronics" });
        await context.SaveChangesAsync();
        var sut = new CategoriesRepository(context);
        var category = new Category { ID = 2, Name = "Computers", dbImage = new byte[] { 1, 2 } };

        // Act
        var result = await sut.AddCategory(category, new List<int> { 1 });

        // Assert
        Assert.Same(category, result);
        var savedCategory = await context.Categories.SingleAsync();
        Assert.Equal("Computers", savedCategory.Name);
        var departmentLink = await context.CategoryDepartments.Include(link => link.Department).SingleAsync();
        Assert.Equal(2, departmentLink.CategoryId);
        Assert.Equal("Electronics", departmentLink.Department.Name);
    }

    [Fact]
    public async Task UpdateCategory_UpdatesFieldsAndReplacesDepartmentLinks()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.AddRange(
            new Department { ID = 1, Name = "Electronics" },
            new Department { ID = 2, Name = "Appliances" });
        context.Categories.Add(new Category { ID = 1, Name = "Old name", dbImage = new byte[] { 1 } });
        context.CategoryDepartments.Add(new CategoryDepartments { CategoryId = 1, DepartmentId = 1 });
        await context.SaveChangesAsync();
        var sut = new CategoriesRepository(context);
        var updatedCategory = new Category { ID = 1, Name = "New name", dbImage = new byte[] { 2, 3 } };

        // Act
        var result = await sut.UpdateCategory(updatedCategory, new List<int> { 2 });

        // Assert
        Assert.Same(updatedCategory, result);
        var savedCategory = await context.Categories.SingleAsync();
        Assert.Equal("New name", savedCategory.Name);
        Assert.Equal(new byte[] { 2, 3 }, savedCategory.dbImage);
        var link = await context.CategoryDepartments.Include(join => join.Department).SingleAsync();
        Assert.Equal(2, link.DepartmentId);
        Assert.Equal("Appliances", link.Department.Name);
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase($"{nameof(CategoriesRepositoryMethodsIntegrationTests)}-{Guid.NewGuid()}")
        .Options);

    private static Laptop CreateLaptop(int id, string name, int categoryId) => new()
    {
        ID = id,
        Name = name,
        Price = 100,
        Amount = 2,
        CategoryId = categoryId,
        Color = "Black",
        RAM = 8,
        HardDiskSize = 256,
        CPU = "CPU",
        GPU = "GPU",
        OperatingSystem = "OS"
    };
}

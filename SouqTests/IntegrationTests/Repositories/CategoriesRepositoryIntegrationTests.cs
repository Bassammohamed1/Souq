using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class CategoriesRepositoryIntegrationTests
{
    [Fact]
    public async Task GetCategoryIDs_ReturnsDistinctCategoryIdsForItemType()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(CategoriesRepositoryIntegrationTests)}-{Guid.NewGuid()}")
            .Options;
        await using var context = new AppDbContext(options);
        context.Categories.AddRange(
            new Category { ID = 1, Name = "Computers" },
            new Category { ID = 2, Name = "Accessories" });
        context.Laptops.AddRange(
            CreateLaptop(11, "Laptop One", 1),
            CreateLaptop(12, "Laptop Two", 1),
            CreateLaptop(13, "Laptop Three", 2));
        await context.SaveChangesAsync();
        var sut = new CategoriesRepository(context);

        // Act
        var result = await sut.GetCategoryIDs<Laptop>();

        // Assert
        Assert.Equal(new[] { 1, 2 }, result.OrderBy(id => id));
    }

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

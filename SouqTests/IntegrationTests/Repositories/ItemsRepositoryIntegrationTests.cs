using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class ItemsRepositoryIntegrationTests
{
    [Fact]
    public async Task GetAllItems_AggregatesAndSortsItemsFromDerivedSets()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(ItemsRepositoryIntegrationTests)}-{Guid.NewGuid()}")
            .Options;
        await using var context = new AppDbContext(options);
        context.Categories.Add(new Category { ID = 1, Name = "Computers" });
        context.Laptops.AddRange(
            CreateLaptop(11, "Work laptop", 900),
            CreateLaptop(12, "Gaming laptop", 1400));
        await context.SaveChangesAsync();
        var sut = new ItemsRepository(context);

        // Act
        var result = (await sut.GetAllItems(1, 1, null, "Price", false)).ToList();

        // Assert
        var item = Assert.Single(result);
        Assert.Equal("Work laptop", item.Name);
        Assert.Equal(900, item.Price);
    }

    private static Laptop CreateLaptop(int id, string name, double price) => new()
    {
        ID = id,
        Name = name,
        Price = price,
        Amount = 3,
        CategoryId = 1,
        Color = "Black",
        RAM = 16,
        HardDiskSize = 512,
        CPU = "CPU",
        GPU = "GPU",
        OperatingSystem = "OS"
    };
}

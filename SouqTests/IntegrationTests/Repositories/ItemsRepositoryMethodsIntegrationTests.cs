using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class ItemsRepositoryMethodsIntegrationTests
{
    [Fact]
    public async Task FindItemByID_ReturnsItemAcrossDerivedSets()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedLaptops(context);
        var sut = new ItemsRepository(context);

        // Act
        var result = await sut.FindItemByID(12);

        // Assert
        Assert.Equal("Gaming laptop", result.Name);
    }

    [Fact]
    public async Task GetLatestItemsWithOrder_SortsAndPagesByRequestedProperty()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedLaptops(context);
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.GetLatestItemsWithOrder<Laptop>(1, 1, "Price", true).ToList();

        // Assert
        Assert.Equal("Gaming laptop", Assert.Single(result).Name);
    }

    [Fact]
    public async Task FilterItems_ReturnsOnlyMatchingItems()
    {
        // Arrange
        await using var context = CreateContext();
        var laptops = new[] { CreateLaptop(11, "Work laptop", 900), CreateLaptop(12, "Gaming laptop", 1400) };
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.FilterItems(laptops, laptop => laptop.Price >= 1000).ToList();

        // Assert
        Assert.Equal("Gaming laptop", Assert.Single(result).Name);
    }

    [Fact]
    public async Task SortItems_ForItems_SortsAscendingAndDescending()
    {
        // Arrange
        await using var context = CreateContext();
        var items = new Item[] { CreateLaptop(11, "Work laptop", 900), CreateLaptop(12, "Gaming laptop", 1400) };
        var sut = new ItemsRepository(context);

        // Act
        var ascending = sut.SortItems(items, "Price", false).ToList();
        var descending = sut.SortItems(items, "Price", true).ToList();

        // Assert
        Assert.Equal(new[] { 900d, 1400d }, ascending.Select(item => item.Price));
        Assert.Equal(new[] { 1400d, 900d }, descending.Select(item => item.Price));
    }

    [Fact]
    public async Task SortItems_ForDerivedItems_SortsByRequestedProperty()
    {
        // Arrange
        await using var context = CreateContext();
        var laptops = new[] { CreateLaptop(11, "Work laptop", 900), CreateLaptop(12, "Gaming laptop", 1400) };
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.SortItems(laptops, "Price", true).ToList();

        // Assert
        Assert.Equal(new[] { 1400d, 900d }, result.Select(item => item.Price));
    }

    [Fact]
    public async Task PaginateItems_ForItems_ReturnsRequestedSlice()
    {
        // Arrange
        await using var context = CreateContext();
        var items = new Item[] { CreateLaptop(11, "One", 100), CreateLaptop(12, "Two", 200), CreateLaptop(13, "Three", 300) };
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.PaginateItems(items, 2, 1).ToList();

        // Assert
        Assert.Equal("Two", Assert.Single(result).Name);
    }

    [Fact]
    public async Task PaginateItems_ForDerivedItems_ReturnsRequestedSlice()
    {
        // Arrange
        await using var context = CreateContext();
        var laptops = new[] { CreateLaptop(11, "One", 100), CreateLaptop(12, "Two", 200), CreateLaptop(13, "Three", 300) };
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.PaginateItems(laptops, 3, 1).ToList();

        // Assert
        Assert.Equal("Three", Assert.Single(result).Name);
    }

    [Fact]
    public async Task ItemDbSet_ReturnsQueryableDerivedSetWithCategory()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedLaptops(context);
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.ItemDbSet<Laptop>().ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal("Computers", item.Category.Name));
    }

    [Fact]
    public async Task FindNavigation_ReturnsMappedCategoryNavigation()
    {
        // Arrange
        await using var context = CreateContext();
        var sut = new ItemsRepository(context);

        // Act
        var result = sut.FindNavigation<Laptop>("Category");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Category", result.Name);
    }

    [Fact]
    public async Task GetAllItems_AppliesPredicateBeforeOrderingAndPaging()
    {
        // Arrange
        await using var context = CreateContext();
        await SeedLaptops(context);
        var sut = new ItemsRepository(context);

        // Act
        var result = (await sut.GetAllItems(1, 10, item => item.Price >= 1000, "Price", true)).ToList();

        // Assert
        var item = Assert.Single(result);
        Assert.Equal("Gaming laptop", item.Name);
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase($"{nameof(ItemsRepositoryMethodsIntegrationTests)}-{Guid.NewGuid()}")
        .Options);

    private static async Task SeedLaptops(AppDbContext context)
    {
        context.Categories.Add(new Category { ID = 1, Name = "Computers" });
        context.Laptops.AddRange(
            CreateLaptop(11, "Work laptop", 900),
            CreateLaptop(12, "Gaming laptop", 1400));
        await context.SaveChangesAsync();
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
        OperatingSystem = "OS",
        AddedOn = DateTime.UtcNow.AddDays(id - 11)
    };
}

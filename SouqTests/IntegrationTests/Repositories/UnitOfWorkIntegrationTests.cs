using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class UnitOfWorkIntegrationTests
{
    [Fact]
    public async Task Constructor_ExposesRepositoriesForAllAggregateTypes()
    {
        // Arrange
        await using var context = CreateContext();

        // Act
        var sut = new UnitOfWork(context);

        // Assert
        Assert.All(new object?[]
        {
            sut.Categories, sut.CategoryDepartments, sut.Departments, sut.Items,
            sut.AirConditioners, sut.Cookers, sut.Fridges, sut.HeadPhones,
            sut.Laptops, sut.TVs, sut.VideoGames, sut.MobilePhones,
            sut.WashingMachines, sut.Comments, sut.Rates, sut.WishLists,
            sut.WishListDetails, sut.ShoppingCarts, sut.CartDetails, sut.Orders,
            sut.OrderDetails, sut.Offers, sut.Chats
        }, Assert.NotNull);
    }

    [Fact]
    public async Task Commit_PersistsChangesMadeThroughRepositories()
    {
        // Arrange
        await using var context = CreateContext();
        var sut = new UnitOfWork(context);
        await sut.Departments.Add(new Department { ID = 1, Name = "Electronics" });

        // Act
        var changes = await sut.Commit();

        // Assert
        Assert.Equal(1, changes);
        Assert.Equal("Electronics", (await context.Departments.SingleAsync()).Name);
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase($"{nameof(UnitOfWorkIntegrationTests)}-{Guid.NewGuid()}")
        .Options);
}

using DomainLayer.Models;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace SouqTests.IntegrationTests.Repositories;

public class RepositoryIntegrationTests
{
    [Fact]
    public async Task GetAllByPredicate_WithPaging_ReturnsMatchingPageFromDatabase()
    {
        // Arrange
        await using var context = CreateContext();
        context.Departments.AddRange(
            new Department { ID = 1, Name = "Appliances" },
            new Department { ID = 2, Name = "Electronics" },
            new Department { ID = 3, Name = "Mobile Phones" });
        await context.SaveChangesAsync();
        var sut = new Repository<Department>(context);

        // Act
        var firstPage = await sut.GetAllByPredicate(1, 1, department => department.Name != "Electronics");
        var secondPage = await sut.GetAllByPredicate(2, 1, department => department.Name != "Electronics");

        // Assert
        Assert.NotEqual(Assert.Single(firstPage).ID, Assert.Single(secondPage).ID);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{nameof(RepositoryIntegrationTests)}-{Guid.NewGuid()}")
            .Options;
        return new AppDbContext(options);
    }
}

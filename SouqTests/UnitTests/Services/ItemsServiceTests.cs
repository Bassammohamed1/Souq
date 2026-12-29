using ApplicationLayer.DTOs;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class ItemsServiceTests
{
    [Fact]
    public async Task SetRate_UpdatesItemWithAverageOfExistingRates()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var items = A.Fake<IItemsRepository>();
        var rates = A.Fake<IRepository<Rate>>();
        var product = new Laptop { ID = 21, Rate = 1 };
        var newRate = new Rate { ItemId = product.ID, ItemType = "Laptops", Value = 5 };
        A.CallTo(() => unitOfWork.Items).Returns(items);
        A.CallTo(() => unitOfWork.Rates).Returns(rates);
        A.CallTo(() => items.GetById(product.ID)).Returns(product);
        A.CallTo(() => rates.GetAllByPredicate(A<System.Linq.Expressions.Expression<Func<Rate, bool>>>._)).Returns(new[]
        {
            new Rate { ItemId = product.ID, ItemType = "Laptops", Value = 3 },
            new Rate { ItemId = product.ID, ItemType = "Laptops", Value = 5 }
        });
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new ItemsService(unitOfWork);

        // Act
        var result = await sut.SetRate(newRate);

        // Assert
        Assert.True(result);
        Assert.Equal(4.0, product.Rate);
        A.CallTo(() => items.Update(product)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetItem_ReturnsRepositoryItem()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var expected = new Laptop { ID = 3, Name = "Item" };
        A.CallTo(() => unitOfWork.Items.FindItemByID(3)).Returns(expected);

        Assert.Same(expected, await new ItemsService(unitOfWork).GetItem(3));
    }

    [Fact]
    public async Task GetItems_DelegatesPaginationSortingAndPredicate()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var items = new[] { new Laptop { ID = 1, Name = "One" } };
        A.CallTo(() => unitOfWork.Items.GetAllItems(2, 10, null, "Name", true)).Returns(items);

        Assert.Equal(items, await new ItemsService(unitOfWork).GetItems(2, 10, null, "Name", true));
    }

    [Fact]
    public void SortItems_DelegatesToRepositorySorting()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var sut = new ItemsService(unitOfWork);
        var source = new[] { new Laptop { ID = 2, Name = "B" }, new Laptop { ID = 1, Name = "A" } };

        sut.SortItems(source, "Name", true);
    }

    [Fact]
    public async Task GetFilteredItems_WithSelectedDepartmentAndProduct_ReturnsPagedItems()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var laptop = new Laptop { ID = 2, Name = "Laptop" };
        A.CallTo(() => unitOfWork.Laptops.GetAll()).Returns(new[] { laptop });
        var sut = new ItemsService(unitOfWork);

        var result = await sut.GetFilteredItems(new List<string> { "Laptops" }, 1, 10);

        Assert.Contains(laptop, result);
    }

    [Fact]
    public async Task GetAllItemsWithSort_ReturnsPagedDto()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var laptop = new Laptop { ID = 1, Name = "Laptop" };
        A.CallTo(() => unitOfWork.Items.GetAllItems(1, int.MaxValue, null, "Name", false)).Returns(new[] { laptop });
        A.CallTo(() => unitOfWork.Items.PaginateItems(A<IEnumerable<Item>>._, 1, 10)).Returns(new[] { laptop });

        var result = await new ItemsService(unitOfWork).GetAllItemsWithSort(1, "Name", false);

        Assert.Equal(1, result.CurrentPage);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetAllItemsWithSortAndFilter_UsesSelectedFiltersAndPaging()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var laptop = new Laptop { ID = 1, Name = "Laptop" };
        A.CallTo(() => unitOfWork.Laptops.GetAll()).Returns(new[] { laptop });
        A.CallTo(() => unitOfWork.Items.SortItems(A<IEnumerable<Item>>._, "Name", false)).Returns(new[] { laptop });
        A.CallTo(() => unitOfWork.Items.PaginateItems(A<IEnumerable<Item>>._, 1, 10)).Returns(new[] { laptop });
        var data = new ProductsDTO();

        var result = await new ItemsService(unitOfWork).GetAllItemsWithSortAndFilter(data, 1, "Laptops", "Name", false);

        Assert.Equal(new[] { "Laptops" }, result.SelectedFilters);
        Assert.Equal(1, result.CurrentPage);
    }

    [Fact]
    public async Task GetAllItemsWithFilter_ReturnsPagedFilteredDto()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var laptop = new Laptop { ID = 1, Name = "Laptop" };
        A.CallTo(() => unitOfWork.Laptops.GetAll()).Returns(new[] { laptop });

        var result = await new ItemsService(unitOfWork).GetAllItemsWithFilter(new ProductsDTO { SelectedFilters = new List<string> { "Laptops" } }, "Name", false);

        Assert.Contains(laptop, result.Items);
    }

    [Fact]
    public async Task GetItemsCategories_WithEmptyKey_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => new ItemsService(A.Fake<IUnitOfWork>()).GetItemsCategories(string.Empty));
    }

    [Fact]
    public async Task GetItemCommentsAndRates_DelegateToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var comments = new[] { new Comment { Id = 1 } };
        var rates = new[] { new Rate { Id = 1 } };
        A.CallTo(() => unitOfWork.Comments.GetAllByPredicate(A<Expression<Func<Comment,bool>>>._, "User")).Returns(comments);
        A.CallTo(() => unitOfWork.Rates.GetAllByPredicate(A<Expression<Func<Rate,bool>>>._)).Returns(rates);
        var sut = new ItemsService(unitOfWork);

        await sut.GetItemComments(1, "Laptops");
        await sut.GetItemRates(1, "Laptops");
        A.CallTo(() => unitOfWork.Comments.GetAllByPredicate(A<Expression<Func<Comment,bool>>>._, "User")).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Rates.GetAllByPredicate(A<Expression<Func<Rate,bool>>>._)).MustHaveHappenedOnceExactly();
    }
}

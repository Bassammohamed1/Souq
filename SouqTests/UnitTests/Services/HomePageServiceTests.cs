using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class HomePageServiceTests
{
    [Fact]
    public async Task GetItemType_ReturnsRuntimeProductType()
    {
        // Arrange
        var items = A.Fake<IItemsService>();
        var product = new Laptop { ID = 31, Name = "Notebook" };
        A.CallTo(() => items.GetItem(product.ID)).Returns(product);
        var sut = new HomePageService(items, A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetItemType(product.ID);

        // Assert
        Assert.Equal(nameof(Laptop), result);
        A.CallTo(() => items.GetItem(product.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetHomePageRelatedData_ReturnsDepartmentsItemsAndOffers()
    {
        var items = A.Fake<IItemsService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var departments = A.Fake<IDepartmentsService>();
        var offers = A.Fake<IOffersService>();
        A.CallTo(() => provider.GetDepartmentsServiceInstance()).Returns(departments);
        A.CallTo(() => provider.GetOffersServiceInstance()).Returns(offers);
        A.CallTo(() => departments.GetDepartments()).Returns(Array.Empty<Department>());
        A.CallTo(() => offers.GetAllOffers()).Returns(Array.Empty<ApplicationLayer.DTOs.OfferDTO>());
        A.CallTo(() => items.GetItems(1, 8, null, "AddedOn", true)).Returns(Array.Empty<Item>());
        A.CallTo(() => items.GetItems(1, 8, null, "Rate", true)).Returns(Array.Empty<Item>());

        var result = await new HomePageService(items, provider).GetHomePageRelatedData();

        Assert.NotNull(result);
        Assert.Empty(result.Departments);
    }

    [Fact]
    public async Task GetAllItems_MapsCategoryPage()
    {
        var items = A.Fake<IItemsService>();
        A.CallTo(() => items.GetItems(1, int.MaxValue, A<System.Linq.Expressions.Expression<Func<Item,bool>>>._, null, null)).Returns(Array.Empty<Item>());
        var sut = new HomePageService(items, A.Fake<IServicesInstanceProvider>());

        var result = await sut.GetAllItems("Laptops", "Name", 1);

        Assert.Equal("Laptops", result.Brand);
        Assert.Equal(1, result.CurrentPage);
    }

    [Fact]
    public async Task GetFilteredItems_WithMatchingItem_ReturnsMatchedItems()
    {
        var items = A.Fake<IItemsService>();
        var laptop = new Laptop { ID = 1, Name = "Gaming Laptop", Category = new Category { Name = "Laptops" } };
        A.CallTo(() => items.GetItems(1, int.MaxValue, null, null, null)).Returns(new[] { laptop });
        A.CallTo(() => items.SortItems(A<IEnumerable<Item>>._, "Name", false)).Returns(new[] { laptop });
        A.CallTo(() => items.PaginateItems(A<IEnumerable<Item>>._, 1, 10)).Returns(new[] { laptop });

        var result = await new HomePageService(items, A.Fake<IServicesInstanceProvider>()).GetFilteredItems("Laptop", 1, "Name");

        Assert.Equal("Laptop", result.SearchPhrase);
        Assert.NotEmpty(result.MatchedItems);
    }

    [Fact]
    public async Task GetHomePageOfferDetails_WhenOfferMissing_ReturnsNull()
    {
        var provider = A.Fake<IServicesInstanceProvider>();
        var offers = A.Fake<IOffersService>();
        A.CallTo(() => provider.GetOffersServiceInstance()).Returns(offers);
        A.CallTo(() => offers.GetOffer(A<int>._)).Returns((Offer)null!);

        var result = await new HomePageService(A.Fake<IItemsService>(), provider).GetHomePageOfferDetails(99);

        Assert.Equal("Index", result.ActionName);
        Assert.Null(result.ItemID);
        Assert.Null(result.ItemOneID);
    }
}

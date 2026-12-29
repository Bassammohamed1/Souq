using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class AppliancesServiceTests
{
    [Fact]
    public async Task GetAllAppliances_DeduplicatesCategoriesAndReturnsDepartmentOffers()
    {
        // Arrange
        var itemsService = A.Fake<IItemsService>();
        var departmentsService = A.Fake<IDepartmentsService>();
        var offersService = A.Fake<IOffersService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var category = new Category { ID = 4, Name = "Cooling" };
        var categories = new[] { category };
        var offers = Array.Empty<DomainLayer.Models.Offer>().AsQueryable();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(itemsService);
        A.CallTo(() => provider.GetDepartmentsServiceInstance()).Returns(departmentsService);
        A.CallTo(() => provider.GetOffersServiceInstance()).Returns(offersService);
        A.CallTo(() => itemsService.GetItemsCategories("Appliances")).Returns(categories);
        A.CallTo(() => departmentsService.GetDepartment("Appliances")).Returns(new Department { Name = "Appliances" });
        A.CallTo(() => offersService.GetOffers("Appliances", null, null)).Returns(offers);
        var sut = new AppliancesService(FakeItEasy.A.Fake<DomainLayer.Interfaces.IUnitOfWork>(), FakeItEasy.A.Fake<IUsersService>(), provider);

        // Act
        var result = await sut.GetAllAppliances();

        // Assert
        Assert.Single(result.Categories);
        Assert.Same(category, result.Categories.Single());
        Assert.Empty(result.Offers);
        A.CallTo(() => itemsService.GetItemsCategories("Appliances")).MustHaveHappened(4, Times.Exactly);
        A.CallTo(() => offersService.GetOffers("Appliances", null, null)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task BrandsAndPriceFilter_ReturnItemsDtos()
    {
        var provider = A.Fake<IServicesInstanceProvider>();
        var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items);
        A.CallTo(() => items.GetCategoryItems<AirConditioner>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => items.GetCategoryItems<Fridge>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        A.CallTo(() => items.GetCategoryItems<Cooker>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable());
        A.CallTo(() => items.GetCategoryItems<WashingMachine>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<AirConditioner>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<Fridge>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<Cooker>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<WashingMachine>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable());
        var sut = new AppliancesService(A.Fake<DomainLayer.Interfaces.IUnitOfWork>(), A.Fake<IUsersService>(), provider);

        Assert.NotNull(await sut.GetBrandsAppliances("Name", 1, "Samsung", false));
        Assert.NotNull(await sut.GetAppliancesWithPriceFilter("Name", 1, 100, 1000, false));
    }
}

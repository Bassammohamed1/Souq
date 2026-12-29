using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class ElectronicsServiceTests
{
    [Fact]
    public async Task GetAllElectronics_DeduplicatesCategoriesAndReturnsDepartmentOffers()
    {
        // Arrange
        var itemsService = A.Fake<IItemsService>();
        var departmentsService = A.Fake<IDepartmentsService>();
        var offersService = A.Fake<IOffersService>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var category = new Category { ID = 5, Name = "Computing" };
        var categories = new[] { category };
        var offers = Array.Empty<DomainLayer.Models.Offer>().AsQueryable();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(itemsService);
        A.CallTo(() => provider.GetDepartmentsServiceInstance()).Returns(departmentsService);
        A.CallTo(() => provider.GetOffersServiceInstance()).Returns(offersService);
        A.CallTo(() => itemsService.GetItemsCategories("Electronics")).Returns(categories);
        A.CallTo(() => departmentsService.GetDepartment("Electronics")).Returns(new Department { Name = "Electronics" });
        A.CallTo(() => offersService.GetOffers("Electronics", null, null)).Returns(offers);
        var sut = new ElectronicsService(FakeItEasy.A.Fake<DomainLayer.Interfaces.IUnitOfWork>(), FakeItEasy.A.Fake<IUsersService>(), provider);

        // Act
        var result = await sut.GetAllElectronics();

        // Assert
        Assert.Single(result.Categories);
        Assert.Same(category, result.Categories.Single());
        Assert.Empty(result.Offers);
        A.CallTo(() => itemsService.GetItemsCategories("Electronics")).MustHaveHappened(3, Times.Exactly);
        A.CallTo(() => offersService.GetOffers("Electronics", null, null)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task BrandsAndPriceFilter_ReturnItemsDtos()
    {
        var provider = A.Fake<IServicesInstanceProvider>();
        var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items);
        A.CallTo(() => items.GetCategoryItems<Laptop>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable());
        A.CallTo(() => items.GetCategoryItems<TV>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable());
        A.CallTo(() => items.GetCategoryItems<HeadPhone>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<Laptop>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<TV>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<HeadPhone>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable());
        var sut = new ElectronicsService(A.Fake<DomainLayer.Interfaces.IUnitOfWork>(), A.Fake<IUsersService>(), provider);

        Assert.NotNull(await sut.GetBrandsElectronics("Name", 1, "Brand", false));
        Assert.NotNull(await sut.GetElectronicsWithPriceFilter("Name", 1, 100, 1000, false));
    }
}

using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class AirConditionersServiceTests
{
    [Fact]
    public async Task GetAirConditioner_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<AirConditioner>>();
        var expected = new AirConditioner { ID = 7, Name = "Quiet AC" };
        A.CallTo(() => unitOfWork.AirConditioners).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new AirConditionersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetAirConditioner(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<AirConditioner>>();
        var airConditioner = new AirConditioner { ID = 7, Name = "Quiet AC" };
        A.CallTo(() => unitOfWork.AirConditioners).Returns(repository);
        A.CallTo(() => repository.Delete(airConditioner)).Returns(airConditioner);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new AirConditionersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(airConditioner);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(airConditioner)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetAirConditioners_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<AirConditioner>>();
        A.CallTo(() => unitOfWork.AirConditioners).Returns(repository);
        var expected = new[] { new AirConditioner { ID = 1, Name = "AC" } };
        A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);

        Assert.Equal(expected, await new AirConditionersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetAirConditioners(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<AirConditioner>>();
        var entity = new AirConditioner { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() };
        A.CallTo(() => unitOfWork.AirConditioners).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity);
        A.CallTo(() => repository.Update(entity)).Returns(entity);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new AirConditionersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        Assert.True((await sut.Add(entity)).Success);
        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var items = A.Fake<IItemsService>();
        var wishing = A.Fake<IWishingListService>();
        var categories = A.Fake<ICategoriesService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items);
        A.CallTo(() => provider.GetWishingListServiceInstance()).Returns(wishing);
        A.CallTo(() => provider.GetCategoriesServiceInstance()).Returns(categories);
        A.CallTo(() => unitOfWork.AirConditioners.GetById(1)).Returns((AirConditioner)null!);
        A.CallTo(() => items.GetCategoryItems<AirConditioner>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => items.GetDiscountedItems<AirConditioner>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => items.GetTopRatedItems<AirConditioner>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => items.GetLatestItems<AirConditioner>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<AirConditioner>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<AirConditioner>().AsQueryable());
        A.CallTo(() => categories.GetSpecificCategories("Appliances")).Returns(Array.Empty<Category>());
        var sut = new AirConditionersService(unitOfWork, A.Fake<IUsersService>(), provider);

        Assert.NotNull(await sut.GetBrandsAirConditioners("Name", 1, "Brand", false));
        Assert.NotNull(await sut.GetDiscountedAirConditioners("Name", 1, false));
        Assert.NotNull(await sut.GetTopRatedAirConditioners("Name", 1, false));
        Assert.NotNull(await sut.GetLatestAirConditioners("Name", 1, false));
        Assert.NotNull(await sut.GetAirConditionersWithPriceFilter("Name", 1, 100, 1000, false));
        Assert.Null(await sut.GetAirConditionerDetails(1));
        Assert.Null(await sut.GetAirConditionerAllComments(1));
        Assert.Empty(await sut.GetSpecificCategoriesForSelectList());
    }
}

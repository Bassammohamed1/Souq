using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class CookersServiceTests
{
    [Fact]
    public async Task GetCooker_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Cooker>>();
        var expected = new Cooker { ID = 8, Name = "Gas cooker" };
        A.CallTo(() => unitOfWork.Cookers).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new CookersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetCooker(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Cooker>>();
        var cooker = new Cooker { ID = 8, Name = "Gas cooker" };
        A.CallTo(() => unitOfWork.Cookers).Returns(repository);
        A.CallTo(() => repository.Delete(cooker)).Returns(cooker);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new CookersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(cooker);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(cooker)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetCookers_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Cooker>>();
        A.CallTo(() => unitOfWork.Cookers).Returns(repository);
        var expected = new[] { new Cooker { ID = 1, Name = "Cooker" } };
        A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);

        Assert.Equal(expected, await new CookersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetCookers(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Cooker>>();
        var entity = new Cooker { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.Cookers).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new CookersService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>(); var categories = A.Fake<ICategoriesService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => provider.GetCategoriesServiceInstance()).Returns(categories); A.CallTo(() => unitOfWork.Cookers.GetById(1)).Returns((Cooker)null!);
        A.CallTo(() => items.GetCategoryItems<Cooker>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable());
        A.CallTo(() => items.GetDiscountedItems<Cooker>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<Cooker>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable()); A.CallTo(() => items.GetLatestItems<Cooker>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<Cooker>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Cooker>().AsQueryable());
        var sut = new CookersService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsCookers("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedCookers("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedCookers("Name", 1, false)); Assert.NotNull(await sut.GetLatestCookers("Name", 1, false)); Assert.NotNull(await sut.GetCookersWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetCookerDetails(1)); Assert.Null(await sut.GetCookerAllComments(1));
    }
}


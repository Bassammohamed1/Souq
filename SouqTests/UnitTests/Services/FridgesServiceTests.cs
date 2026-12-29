using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class FridgesServiceTests
{
    [Fact]
    public async Task GetFridge_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Fridge>>();
        var expected = new Fridge { ID = 9, Name = "Cool fridge" };
        A.CallTo(() => unitOfWork.Fridges).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new FridgesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetFridge(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Fridge>>();
        var fridge = new Fridge { ID = 9, Name = "Cool fridge" };
        A.CallTo(() => unitOfWork.Fridges).Returns(repository);
        A.CallTo(() => repository.Delete(fridge)).Returns(fridge);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new FridgesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(fridge);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(fridge)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetFridges_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<Fridge>>(); A.CallTo(() => unitOfWork.Fridges).Returns(repository);
        var expected = new[] { new Fridge { ID = 1, Name = "Fridge" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new FridgesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetFridges(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<Fridge>>(); var entity = new Fridge { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.Fridges).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new FridgesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>(); var categories = A.Fake<ICategoriesService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => provider.GetCategoriesServiceInstance()).Returns(categories);
        A.CallTo(() => unitOfWork.Fridges.GetById(1)).Returns((Fridge)null!);
        A.CallTo(() => items.GetCategoryItems<Fridge>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        A.CallTo(() => items.GetDiscountedItems<Fridge>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        A.CallTo(() => items.GetTopRatedItems<Fridge>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        A.CallTo(() => items.GetLatestItems<Fridge>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        A.CallTo(() => items.GetItemsFilteredByPrice<Fridge>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Fridge>().AsQueryable());
        var sut = new FridgesService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsFridges("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedFridges("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedFridges("Name", 1, false)); Assert.NotNull(await sut.GetLatestFridges("Name", 1, false)); Assert.NotNull(await sut.GetFridgesWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetFridgeDetails(1)); Assert.Null(await sut.GetFridgeAllComments(1));
    }
}


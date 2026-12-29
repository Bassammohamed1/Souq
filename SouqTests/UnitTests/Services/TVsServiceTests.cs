using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class TVsServiceTests
{
    [Fact]
    public async Task GetTV_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<TV>>();
        var expected = new TV { ID = 13, Name = "4K television" };
        A.CallTo(() => unitOfWork.TVs).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new TVsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetTV(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<TV>>();
        var tv = new TV { ID = 13, Name = "4K television" };
        A.CallTo(() => unitOfWork.TVs).Returns(repository);
        A.CallTo(() => repository.Delete(tv)).Returns(tv);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new TVsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(tv);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(tv)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetTVs_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<TV>>(); A.CallTo(() => unitOfWork.TVs).Returns(repository);
        var expected = new[] { new TV { ID = 1, Name = "TV" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new TVsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetTVs(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<TV>>(); var entity = new TV { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.TVs).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new TVsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => unitOfWork.TVs.GetById(1)).Returns((TV)null!);
        A.CallTo(() => items.GetCategoryItems<TV>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable()); A.CallTo(() => items.GetDiscountedItems<TV>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<TV>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable()); A.CallTo(() => items.GetLatestItems<TV>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<TV>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<TV>().AsQueryable());
        var sut = new TVsService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsTVs("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedTVs("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedTVs("Name", 1, false)); Assert.NotNull(await sut.GetLatestTVs("Name", 1, false)); Assert.NotNull(await sut.GetTVsWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetTVDetails(1)); Assert.Null(await sut.GetTVAllComments(1));
    }
}


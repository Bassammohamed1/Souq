using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class HeadPhonesServiceTests
{
    [Fact]
    public async Task GetHeadPhone_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<HeadPhone>>();
        var expected = new HeadPhone { ID = 10, Name = "Studio headphones" };
        A.CallTo(() => unitOfWork.HeadPhones).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new HeadPhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetHeadPhone(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<HeadPhone>>();
        var headphones = new HeadPhone { ID = 10, Name = "Studio headphones" };
        A.CallTo(() => unitOfWork.HeadPhones).Returns(repository);
        A.CallTo(() => repository.Delete(headphones)).Returns(headphones);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new HeadPhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(headphones);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(headphones)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetHeadPhones_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<HeadPhone>>(); A.CallTo(() => unitOfWork.HeadPhones).Returns(repository);
        var expected = new[] { new HeadPhone { ID = 1, Name = "Headphones" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new HeadPhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetHeadPhones(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<HeadPhone>>(); var entity = new HeadPhone { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.HeadPhones).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new HeadPhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => unitOfWork.HeadPhones.GetById(1)).Returns((HeadPhone)null!);
        A.CallTo(() => items.GetCategoryItems<HeadPhone>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable()); A.CallTo(() => items.GetDiscountedItems<HeadPhone>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<HeadPhone>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable()); A.CallTo(() => items.GetLatestItems<HeadPhone>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<HeadPhone>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<HeadPhone>().AsQueryable());
        var sut = new HeadPhonesService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsHeadPhones("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedHeadPhones("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedHeadPhones("Name", 1, false)); Assert.NotNull(await sut.GetLatestHeadPhones("Name", 1, false)); Assert.NotNull(await sut.GetHeadPhonesWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetHeadPhoneDetails(1)); Assert.Null(await sut.GetHeadPhoneAllComments(1));
    }
}


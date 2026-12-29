using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class MobilePhonesServiceTests
{
    [Fact]
    public async Task GetMobilePhone_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<MobilePhone>>();
        var expected = new MobilePhone { ID = 12, Name = "Smart phone" };
        A.CallTo(() => unitOfWork.MobilePhones).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new MobilePhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetMobilePhone(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<MobilePhone>>();
        var phone = new MobilePhone { ID = 12, Name = "Smart phone" };
        A.CallTo(() => unitOfWork.MobilePhones).Returns(repository);
        A.CallTo(() => repository.Delete(phone)).Returns(phone);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new MobilePhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(phone);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(phone)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetMobilePhones_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<MobilePhone>>(); A.CallTo(() => unitOfWork.MobilePhones).Returns(repository);
        var expected = new[] { new MobilePhone { ID = 1, Name = "Phone" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new MobilePhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetMobilePhones(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<MobilePhone>>(); var entity = new MobilePhone { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.MobilePhones).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new MobilePhonesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => unitOfWork.MobilePhones.GetById(1)).Returns((MobilePhone)null!);
        A.CallTo(() => items.GetCategoryItems<MobilePhone>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<MobilePhone>().AsQueryable()); A.CallTo(() => items.GetDiscountedItems<MobilePhone>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<MobilePhone>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<MobilePhone>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<MobilePhone>().AsQueryable()); A.CallTo(() => items.GetLatestItems<MobilePhone>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<MobilePhone>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<MobilePhone>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<MobilePhone>().AsQueryable());
        var sut = new MobilePhonesService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsMobilePhones("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedMobilePhones("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedMobilePhones("Name", 1, false)); Assert.NotNull(await sut.GetLatestMobilePhones("Name", 1, false)); Assert.NotNull(await sut.GetMobilePhonesWithPriceFilter("Name", 1, 100, 1000, false)); Assert.NotNull(await sut.GetMobilePhonesWithStorageFilter("Name", 1, 128, false)); Assert.Null(await sut.GetMobilePhoneDetails(1)); Assert.Null(await sut.GetMobilePhoneAllComments(1));
    }
}


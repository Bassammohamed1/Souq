using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class LaptopsServiceTests
{
    [Fact]
    public async Task GetLaptop_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Laptop>>();
        var expected = new Laptop { ID = 11, Name = "Ultrabook" };
        A.CallTo(() => unitOfWork.Laptops).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new LaptopsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetLaptop(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Laptop>>();
        var laptop = new Laptop { ID = 11, Name = "Ultrabook" };
        A.CallTo(() => unitOfWork.Laptops).Returns(repository);
        A.CallTo(() => repository.Delete(laptop)).Returns(laptop);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new LaptopsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(laptop);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(laptop)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetLaptops_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<Laptop>>(); A.CallTo(() => unitOfWork.Laptops).Returns(repository);
        var expected = new[] { new Laptop { ID = 1, Name = "Laptop" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new LaptopsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetLaptops(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<Laptop>>(); var entity = new Laptop { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.Laptops).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new LaptopsService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => unitOfWork.Laptops.GetById(1)).Returns((Laptop)null!);
        A.CallTo(() => items.GetCategoryItems<Laptop>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable()); A.CallTo(() => items.GetDiscountedItems<Laptop>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<Laptop>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable()); A.CallTo(() => items.GetLatestItems<Laptop>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<Laptop>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<Laptop>().AsQueryable());
        var sut = new LaptopsService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsLaptops("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedLaptops("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedLaptops("Name", 1, false)); Assert.NotNull(await sut.GetLatestLaptops("Name", 1, false)); Assert.NotNull(await sut.GetLaptopsWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetLaptopDetails(1)); Assert.Null(await sut.GetLaptopAllComments(1));
    }
}


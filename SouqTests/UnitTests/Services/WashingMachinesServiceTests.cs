using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class WashingMachinesServiceTests
{
    [Fact]
    public async Task GetWashingMachine_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<WashingMachine>>();
        var expected = new WashingMachine { ID = 15, Name = "Front load washer" };
        A.CallTo(() => unitOfWork.WashingMachines).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new WashingMachinesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetWashingMachine(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<WashingMachine>>();
        var washer = new WashingMachine { ID = 15, Name = "Front load washer" };
        A.CallTo(() => unitOfWork.WashingMachines).Returns(repository);
        A.CallTo(() => repository.Delete(washer)).Returns(washer);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new WashingMachinesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(washer);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(washer)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetWashingMachines_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<WashingMachine>>(); A.CallTo(() => unitOfWork.WashingMachines).Returns(repository);
        var expected = new[] { new WashingMachine { ID = 1, Name = "Machine" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new WashingMachinesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetWashingMachines(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<WashingMachine>>(); var entity = new WashingMachine { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.WashingMachines).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new WashingMachinesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => unitOfWork.WashingMachines.GetById(1)).Returns((WashingMachine)null!);
        A.CallTo(() => items.GetCategoryItems<WashingMachine>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable()); A.CallTo(() => items.GetDiscountedItems<WashingMachine>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<WashingMachine>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable()); A.CallTo(() => items.GetLatestItems<WashingMachine>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<WashingMachine>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<WashingMachine>().AsQueryable());
        var sut = new WashingMachinesService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsWashingMachines("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedWashingMachines("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedWashingMachines("Name", 1, false)); Assert.NotNull(await sut.GetLatestWashingMachines("Name", 1, false)); Assert.NotNull(await sut.GetWashingMachinesWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetWashingMachineDetails(1)); Assert.Null(await sut.GetWashingMachineAllComments(1));
    }
}


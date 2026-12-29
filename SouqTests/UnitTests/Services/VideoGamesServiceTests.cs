using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class VideoGamesServiceTests
{
    [Fact]
    public async Task GetVideoGame_ReturnsRepositoryEntity()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<VideoGame>>();
        var expected = new VideoGame { ID = 14, Name = "Racing game" };
        A.CallTo(() => unitOfWork.VideoGames).Returns(repository);
        A.CallTo(() => repository.GetById(expected.ID)).Returns(expected);
        var sut = new VideoGamesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.GetVideoGame(expected.ID);

        // Assert
        Assert.Same(expected, result);
        A.CallTo(() => repository.GetById(expected.ID)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Delete_WhenRepositoryAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<VideoGame>>();
        var game = new VideoGame { ID = 14, Name = "Racing game" };
        A.CallTo(() => unitOfWork.VideoGames).Returns(repository);
        A.CallTo(() => repository.Delete(game)).Returns(game);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new VideoGamesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.Delete(game);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => repository.Delete(game)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetVideoGames_DelegatesPagingToRepository()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<VideoGame>>(); A.CallTo(() => unitOfWork.VideoGames).Returns(repository);
        var expected = new[] { new VideoGame { ID = 1, Name = "Game" } }; A.CallTo(() => repository.GetAll(1, 10)).Returns(expected);
        Assert.Equal(expected, await new VideoGamesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>()).GetVideoGames(1, 10));
    }

    [Fact]
    public async Task AddAndUpdate_WhenRepositoryAndCommitSucceed_ReturnSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var repository = A.Fake<IRepository<VideoGame>>(); var entity = new VideoGame { ID = 7, clientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() }; A.CallTo(() => unitOfWork.VideoGames).Returns(repository);
        A.CallTo(() => repository.Add(entity)).Returns(entity); A.CallTo(() => repository.Update(entity)).Returns(entity); A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new VideoGamesService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());
        Assert.True((await sut.Add(entity)).Success);        Assert.True((await sut.Update(entity)).Success);
    }

    [Fact]
    public async Task CatalogFilterAndDetailMethods_ReturnCallerVisibleDtos()
    {
        var unitOfWork = A.Fake<IUnitOfWork>(); var provider = A.Fake<IServicesInstanceProvider>(); var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items); A.CallTo(() => unitOfWork.VideoGames.GetById(1)).Returns((VideoGame)null!);
        A.CallTo(() => items.GetCategoryItems<VideoGame>(A<string>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<VideoGame>().AsQueryable()); A.CallTo(() => items.GetDiscountedItems<VideoGame>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<VideoGame>().AsQueryable()); A.CallTo(() => items.GetTopRatedItems<VideoGame>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<VideoGame>().AsQueryable()); A.CallTo(() => items.GetLatestItems<VideoGame>(A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<VideoGame>().AsQueryable()); A.CallTo(() => items.GetItemsFilteredByPrice<VideoGame>(A<int>._, A<int>._, A<int>._, A<int>._, A<string>._, A<bool>._)).Returns(Array.Empty<VideoGame>().AsQueryable());
        var sut = new VideoGamesService(unitOfWork, A.Fake<IUsersService>(), provider);
        Assert.NotNull(await sut.GetBrandsVideoGames("Name", 1, "Brand", false)); Assert.NotNull(await sut.GetDiscountedVideoGames("Name", 1, false)); Assert.NotNull(await sut.GetTopRatedVideoGames("Name", 1, false)); Assert.NotNull(await sut.GetLatestVideoGames("Name", 1, false)); Assert.NotNull(await sut.GetVideoGamesWithPriceFilter("Name", 1, 100, 1000, false)); Assert.Null(await sut.GetVideoGameDetails(1)); Assert.Null(await sut.GetVideoGameAllComments(1));
    }
}


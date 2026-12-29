using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models.Wishing_List;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class WishingListServiceTests
{
    [Fact]
    public async Task HasUserLiked_WhenUserIsNull_ReturnsFalseWithoutRepositoryAccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var sut = new WishingListService(unitOfWork, A.Fake<IUsersService>(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.HasUserLiked(null!, 25, "Laptops");

        // Assert
        Assert.False(result);
        A.CallTo(() => unitOfWork.WishLists).MustNotHaveHappened();
        A.CallTo(() => unitOfWork.Commit()).MustNotHaveHappened();
    }

    [Fact]
    public async Task Add_WhenNoAuthenticatedUser_ThrowsInvalidOperationException()
    {
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns(string.Empty);
        var sut = new WishingListService(A.Fake<IUnitOfWork>(), users, A.Fake<IServicesInstanceProvider>());

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.Add(1, "TVs"));
    }

    [Fact]
    public async Task TotalItemsInWishingList_WhenListMissing_ThrowsInvalidOperationException()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => unitOfWork.WishLists.GetByPredicate(A<System.Linq.Expressions.Expression<Func<DomainLayer.Models.Wishing_List.WishingList, bool>>>._))
            .Returns((DomainLayer.Models.Wishing_List.WishingList)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() => new WishingListService(unitOfWork, users, A.Fake<IServicesInstanceProvider>()).TotalItemsInWishingList());
    }

    [Fact]
    public async Task Add_WhenAuthenticatedAndListMissing_CreatesListAndDetail()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns("u1");
        var created = new WishingList { Id = 1, UserId = "u1", WishingListDetails = new List<WishingListDetails>() };
        A.CallTo(() => unitOfWork.WishLists.GetByPredicate(A<Expression<Func<WishingList,bool>>>._)).ReturnsNextFromSequence((WishingList)null!, created);
        A.CallTo(() => unitOfWork.WishLists.Add(A<WishingList>._)).Returns(created);
        A.CallTo(() => unitOfWork.WishListDetails.GetAllByPredicate(A<Expression<Func<WishingListDetails,bool>>>._)).Returns(Array.Empty<WishingListDetails>());

        var result = await new WishingListService(unitOfWork, users, A.Fake<IServicesInstanceProvider>()).Add(1, "TVs");

        Assert.Equal(0, result);
    }

    [Fact]
    public async Task Remove_WhenAuthenticatedAndDetailsMissing_ThrowsInvalidOperationException()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => unitOfWork.WishLists.GetByPredicate(A<Expression<Func<WishingList,bool>>>._)).Returns(new WishingList { Id = 1, UserId = "u1" });
        A.CallTo(() => unitOfWork.WishListDetails.GetByPredicate(A<Expression<Func<WishingListDetails,bool>>>._)).Returns((WishingListDetails)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() => new WishingListService(unitOfWork, users, A.Fake<IServicesInstanceProvider>()).Remove(1, "TVs"));
    }

    [Fact]
    public async Task UserWishingList_WhenListMissing_CreatesListAndReturnsEmpty()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var users = A.Fake<IUsersService>();
        A.CallTo(() => users.GetUserId()).Returns("u1");
        A.CallTo(() => unitOfWork.WishLists.GetByPredicate(A<Expression<Func<WishingList,bool>>>._, "WishingListDetails")).Returns((WishingList)null!);

        var sut = new WishingListService(unitOfWork, users, A.Fake<IServicesInstanceProvider>());
        var result = await sut.UserWishingList(1);

        Assert.Empty(result);
        A.CallTo(() => unitOfWork.WishLists.Add(A<WishingList>.That.Matches(list => list.UserId == "u1"))).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }
}

using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class UserInteractionsServiceTests
{
    [Fact]
    public async Task AddComment_WhenInsertAndCommitSucceed_ReturnsSuccess()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var comments = A.Fake<IRepository<Comment>>();
        var comment = new Comment { Id = 3, ItemId = 12, ItemType = "Laptops", Value = "Helpful review" };
        A.CallTo(() => unitOfWork.Comments).Returns(comments);
        A.CallTo(() => comments.Add(comment)).Returns(comment);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new UserInteractionsService(unitOfWork, A.Fake<IServicesInstanceProvider>());

        // Act
        var result = await sut.AddComment(comment);

        // Assert
        Assert.True(result.Success);
        A.CallTo(() => comments.Add(comment)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task AddRate_WhenInsertAndCommitSucceed_ReturnsSuccess()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var rates = A.Fake<IRepository<Rate>>();
        var rate = new Rate { Id = 2, Value = 5 };
        A.CallTo(() => unitOfWork.Rates).Returns(rates);
        A.CallTo(() => rates.Add(rate)).Returns(rate);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var provider = A.Fake<IServicesInstanceProvider>();
        var items = A.Fake<IItemsService>();
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items);
        A.CallTo(() => items.SetRate(rate)).Returns(true);

        Assert.True((await new UserInteractionsService(unitOfWork, provider).AddRate(rate)).Success);
    }
}

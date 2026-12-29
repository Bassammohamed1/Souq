using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Chat;
using FakeItEasy;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class ChatsServiceTests
{
    [Fact]
    public async Task GetChatMessages_ReturnsBothSidesInDateOrder()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<ChatMessage>>();
        var newer = new ChatMessage { Id = 2, SenderId = "buyer", ReceiverId = "admin", MessageContent = "Reply", MessageDate = new DateTime(2026, 1, 2) };
        var older = new ChatMessage { Id = 1, SenderId = "admin", ReceiverId = "buyer", MessageContent = "Question", MessageDate = new DateTime(2026, 1, 1) };
        A.CallTo(() => unitOfWork.Chats).Returns(repository);
        A.CallTo(() => repository.GetAllByPredicate(A<Expression<Func<ChatMessage, bool>>>._)).Returns(new[] { newer, older });
        var sut = new ChatsService(IdentityTestManagerFactory.CreateUserManager(), unitOfWork);

        // Act
        var result = (await sut.GetChatMessages("buyer", "admin")).ToList();

        // Assert
        Assert.Equal(new[] { older, newer }, result);
        A.CallTo(() => repository.GetAllByPredicate(A<Expression<Func<ChatMessage, bool>>>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetAdminChats_WhenNoMessages_ReturnsEmptyMappedList()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var chats = A.Fake<IRepository<ChatMessage>>();
        A.CallTo(() => unitOfWork.Chats).Returns(chats);
        A.CallTo(() => chats.GetAllByPredicate(A<Expression<Func<ChatMessage,bool>>>._)).Returns(Array.Empty<ChatMessage>());

        var result = await new ChatsService(IdentityTestManagerFactory.CreateUserManager(), unitOfWork).GetAdminChats("admin");

        Assert.Empty(result.Users);
    }
}

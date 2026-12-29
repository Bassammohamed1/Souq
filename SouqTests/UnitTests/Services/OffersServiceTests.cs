using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Linq.Expressions;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class OffersServiceTests
{
    [Fact]
    public async Task GetAllOffers_MapsBuyOneGetOneAndPromoCodeFields()
    {
        // Arrange
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Offer>>();
        var bogo = new Offer { ID = 6, OfferType = OfferType.BuyOneGetOne, ItemOneID = 10, ItemTwoID = 11 };
        var promo = new Offer { ID = 7, OfferType = OfferType.PromoCode, PromoCode = "SAVE", PromoDiscountType = "fixed", PromoDiscountValue = 5 };
        A.CallTo(() => unitOfWork.Offers).Returns(repository);
        A.CallTo(() => repository.GetAll()).Returns(new[] { bogo, promo });
        var sut = new OffersService(unitOfWork, A.Fake<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), A.Fake<IServicesInstanceProvider>());

        // Act
        var result = (await sut.GetAllOffers()).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(OfferType.BuyOneGetOne, result[0].OfferType);
        Assert.Equal(10, result[0].ItemOneID);
        Assert.Equal(11, result[0].ItemTwoID);
        Assert.Equal("SAVE", result[1].PromoCode);
        Assert.Equal("fixed", result[1].PromoDiscountType);
        Assert.Equal(5, result[1].PromoDiscountValue);
        A.CallTo(() => repository.GetAll()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task GetOffers_WithDepartmentFilters_ReturnsDistinctOffers()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Offer>>();
        var offer = new Offer { ID = 1, DepartmentName = "Electronics" };
        A.CallTo(() => unitOfWork.Offers).Returns(repository);
        A.CallTo(() => repository.GetAllByPredicate(A<Expression<Func<Offer, bool>>>._)).Returns(new[] { offer });
        var sut = new OffersService(unitOfWork, A.Fake<IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), A.Fake<IServicesInstanceProvider>());

        Assert.Contains(offer, await sut.GetOffers("Electronics", null, null));
    }

    [Fact]
    public async Task IsPromoCodeExist_ReturnsMatchingOffer()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Offer>>();
        var offer = new Offer { ID = 2, PromoCode = "SAVE" };
        A.CallTo(() => unitOfWork.Offers).Returns(repository);
        A.CallTo(() => repository.GetByPredicate(A<Expression<Func<Offer, bool>>>._)).Returns(offer);
        var sut = new OffersService(unitOfWork, A.Fake<IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), A.Fake<IServicesInstanceProvider>());

        Assert.Same(offer, await sut.IsPromoCodeExist("SAVE"));
    }

    [Fact]
    public async Task GetOfferWithRelatedData_ById_ReturnsOffer()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Offer>>();
        var offer = new Offer { ID = 9, DepartmentName = "Electronics", CategoryName = "Laptops" };
        A.CallTo(() => unitOfWork.Offers).Returns(repository);
        A.CallTo(() => repository.GetById(9)).Returns(offer);
        var sut = new OffersService(unitOfWork, A.Fake<IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), A.Fake<IServicesInstanceProvider>());

        Assert.Equal(9, (await sut.GetOfferWithRelatedData(9)).ID);
    }

    [Fact]
    public async Task GetOfferAndGetOfferWithRelatedDataWithoutId_ReturnEntities()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Offer>>();
        var offer = new Offer { ID = 10, DepartmentName = "Electronics" };
        A.CallTo(() => unitOfWork.Offers).Returns(repository);
        A.CallTo(() => repository.GetById(10)).Returns(offer);
        A.CallTo(() => repository.GetAll()).Returns(new[] { offer });
        var sut = new OffersService(unitOfWork, A.Fake<IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), A.Fake<IServicesInstanceProvider>());

        Assert.Same(offer, await sut.GetOffer(10));
        Assert.NotNull(await sut.GetOfferWithRelatedData());
    }

    [Fact]
    public async Task CreateUpdateAndDeleteOffer_ReturnCommitResults()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IRepository<Offer>>();
        var offer = new Offer { ID = 11 };
        var dto = new ApplicationLayer.DTOs.OfferDTO { ID = 11, OfferType = DomainLayer.Enums.OfferType.PromoCode, ClientFile = A.Fake<Microsoft.AspNetCore.Http.IFormFile>() };
        A.CallTo(() => unitOfWork.Offers).Returns(repository);
        A.CallTo(() => repository.Add(A<Offer>._)).Returns(offer);
        A.CallTo(() => repository.Update(A<Offer>._)).Returns(offer);
        A.CallTo(() => repository.Delete(A<Offer>._)).Returns(offer);
        A.CallTo(() => unitOfWork.Commit()).Returns(1);
        var sut = new OffersService(unitOfWork, A.Fake<IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), A.Fake<IServicesInstanceProvider>());

        Assert.True((await sut.CreateOffer(dto)).Success);
        Assert.True((await sut.UpdateOffer(dto)).Success);
        Assert.True((await sut.DeleteOffer(11)).Success);
    }

    [Fact]
    public async Task GetBOGOGetItem_ReturnsLinkedGetItem()
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var provider = A.Fake<IServicesInstanceProvider>();
        var items = A.Fake<IItemsService>();
        var buy = new Laptop { ID = 1, Name = "Buy", IsBOGOBuy = true };
        var get = new Laptop { ID = 2, Name = "Get" };
        A.CallTo(() => provider.GetItemsServiceInstance()).Returns(items);
        A.CallTo(() => items.GetItem(1)).Returns(buy);
        A.CallTo(() => items.GetItem(2)).Returns(get);
        A.CallTo(() => unitOfWork.Offers.GetByPredicate(A<Expression<Func<Offer,bool>>>._)).Returns(new Offer { ItemTwoID = 2 });
        var sut = new OffersService(unitOfWork, A.Fake<IEmailSender>(), IdentityTestManagerFactory.CreateUserManager(), provider);

        Assert.Same(get, await sut.GetBOGOGetItem(buy));
    }
}

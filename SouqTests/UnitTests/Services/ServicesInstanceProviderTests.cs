using ApplicationLayer.Interfaces.ServicesInterfaces;
using ApplicationLayer.Services;
using FakeItEasy;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SouqTests.UnitTests.Services;

public class ServicesInstanceProviderTests
{
    [Fact]
    public void GetItemsServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<IItemsService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetItemsServiceInstance());
    }

    [Fact]
    public void GetWishingListServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<IWishingListService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetWishingListServiceInstance());
    }

    [Fact]
    public void GetCartServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<ICartService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetCartServiceInstance());
    }

    [Fact]
    public void GetOffersServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<IOffersService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetOffersServiceInstance());
    }

    [Fact]
    public void GetOrdersServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<IOrdersService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetOrdersServiceInstance());
    }

    [Fact]
    public void GetCategoriesServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<ICategoriesService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetCategoriesServiceInstance());
    }

    [Fact]
    public void GetDepartmentsServiceInstance_ReturnsRegisteredService()
    {
        var expected = A.Fake<IDepartmentsService>();
        var services = new ServiceCollection().AddSingleton(expected).BuildServiceProvider();
        var sut = new ServicesInstanceProvider(services);
        Assert.Same(expected, sut.GetDepartmentsServiceInstance());
    }
}

using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using DomainLayer.Models.Chat;
using DomainLayer.Models.Wishing_List;

namespace DomainLayer.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoriesRepository Categories { get; }
        IRepository<CategoryDepartments> CategoryDepartments { get; }
        IRepository<Department> Departments { get; }
        IItemsRepository Items { get; }
        IRepository<AirConditioner> AirConditioners { get; }
        IRepository<Cooker> Cookers { get; }
        IRepository<Fridge> Fridges { get; }
        IRepository<HeadPhone> HeadPhones { get; }
        IRepository<Laptop> Laptops { get; }
        IRepository<TV> TVs { get; }
        IRepository<VideoGame> VideoGames { get; }
        IRepository<MobilePhone> MobilePhones { get; }
        IRepository<WashingMachine> WashingMachines { get; }
        IRepository<Comment> Comments { get; }
        IRepository<Rate> Rates { get; }
        IRepository<WishingList> WishLists { get; }
        IRepository<WishingListDetails> WishListDetails { get; }
        IRepository<ShoppingCart> ShoppingCarts { get; }
        IRepository<CartDetails> CartDetails { get; }
        IOrdersRepository Orders { get; }
        IRepository<OrderDetails> OrderDetails { get; }
        IRepository<Offer> Offers { get; }
        IRepository<ChatMessage> Chats { get; }
        Task<int> Commit();
    }
}

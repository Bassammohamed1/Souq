using DomainLayer.Interfaces;
using DomainLayer.Models;
using DomainLayer.Models.Cart_Orders;
using DomainLayer.Models.Chat;
using DomainLayer.Models.Wishing_List;
using InfrastructureLayer.Data;

namespace InfrastructureLayer.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Categories = new CategoriesRepository(_context);
            CategoryDepartments = new Repository<CategoryDepartments>(_context);
            Departments = new Repository<Department>(_context);
            Items = new ItemsRepository(_context);
            AirConditioners = new Repository<AirConditioner>(_context);
            Cookers = new Repository<Cooker>(_context);
            Fridges = new Repository<Fridge>(_context);
            HeadPhones = new Repository<HeadPhone>(_context);
            Laptops = new Repository<Laptop>(_context);
            TVs = new Repository<TV>(_context);
            VideoGames = new Repository<VideoGame>(_context);
            MobilePhones = new Repository<MobilePhone>(_context);
            WashingMachines = new Repository<WashingMachine>(_context);
            Comments = new Repository<Comment>(_context);
            Rates = new Repository<Rate>(_context);
            WishLists = new Repository<WishingList>(_context);
            WishListDetails = new Repository<WishingListDetails>(_context);
            Orders = new OrdersRepository(_context);
            OrderDetails = new Repository<OrderDetails>(_context);
            Offers = new Repository<Offer>(_context);
            ShoppingCarts = new Repository<ShoppingCart>(_context);
            CartDetails = new Repository<CartDetails>(_context);
            Chats = new Repository<ChatMessage>(_context);
        }

        public ICategoriesRepository Categories { get; private set; }
        public IRepository<CategoryDepartments> CategoryDepartments { get; private set; }
        public IRepository<Department> Departments { get; private set; }
        public IItemsRepository Items { get; private set; }
        public IRepository<AirConditioner> AirConditioners { get; private set; }
        public IRepository<Cooker> Cookers { get; private set; }
        public IRepository<Fridge> Fridges { get; private set; }
        public IRepository<HeadPhone> HeadPhones { get; private set; }
        public IRepository<Laptop> Laptops { get; private set; }
        public IRepository<TV> TVs { get; private set; }
        public IRepository<VideoGame> VideoGames { get; private set; }
        public IRepository<MobilePhone> MobilePhones { get; private set; }
        public IRepository<WashingMachine> WashingMachines { get; private set; }
        public IRepository<Comment> Comments { get; private set; }
        public IRepository<Rate> Rates { get; private set; }
        public IRepository<WishingList> WishLists { get; private set; }
        public IRepository<WishingListDetails> WishListDetails { get; private set; }
        public IRepository<ShoppingCart> ShoppingCarts { get; }
        public IRepository<CartDetails> CartDetails { get; }
        public IOrdersRepository Orders { get; private set; }
        public IRepository<OrderDetails> OrderDetails { get; private set; }
        public IRepository<Offer> Offers { get; private set; }
        public IRepository<ChatMessage> Chats { get; private set; }

        public async Task<int> Commit()
        {
            return await _context.SaveChangesAsync();
        }

        async void IDisposable.Dispose()
        {
            await _context.DisposeAsync();
        }
    }
}

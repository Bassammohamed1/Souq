using DomainLayer.Interfaces;
using DomainLayer.Models.Cart_Orders;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repository
{
    public class OrdersRepository : Repository<Order>, IOrdersRepository
    {
        private readonly AppDbContext _context;

        public OrdersRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            return await _context.Orders.AsNoTracking().AsSplitQuery()
                .Include(o => o.User).Include(o => o.OrderDetails)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetAllOrders(int pageNumber, int pageSize)
        {
            return await _context.Orders.AsNoTracking().AsSplitQuery()
                .Include(o => o.User).Include(o => o.OrderDetails)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ToListAsync();
        }

        public IQueryable<Order> GetUserOrders(int pageNumber, int pageSize, string userID)
        {
            return _context.Orders.AsNoTracking().AsSplitQuery()
               .Include(o => o.User).Include(o => o.OrderDetails)
               .Where(o => o.UserID == userID)
               .Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }
    }
}
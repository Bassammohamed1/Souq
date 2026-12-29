using DomainLayer.Models;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq.Expressions;

namespace DomainLayer.Interfaces
{
    public interface IItemsRepository : IRepository<Item>
    {
        Task<Item> FindItemByID(int ID);
        Task<IEnumerable<Item>> GetAllItems(int pageNumber, int pageSize, Expression<Func<Item, bool>>? predicate, string? orderKey, bool? des);
        IQueryable<T> GetLatestItemsWithOrder<T>(int pageNumber, int pageSize, string orderKey, bool des) where T : Item;
        IQueryable<T> FilterItems<T>(IEnumerable<T> items, Expression<Func<T, bool>> predicate) where T : Item;
        IEnumerable<Item> SortItems(IEnumerable<Item> items, string key, bool des);
        IEnumerable<T> SortItems<T>(IEnumerable<T> items, string key, bool des) where T : Item;
        IEnumerable<Item> PaginateItems(IEnumerable<Item> items, int pageNumber, int pageSize);
        IEnumerable<T> PaginateItems<T>(IEnumerable<T> items, int pageNumber, int pageSize) where T : Item;
        IQueryable<T> ItemDbSet<T>() where T : class;
        INavigation FindNavigation<T>(string key) where T : Item;
    }
}
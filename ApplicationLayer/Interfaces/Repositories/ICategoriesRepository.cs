using DomainLayer.Models;

namespace DomainLayer.Interfaces
{
    public interface ICategoriesRepository : IRepository<Category>
    {
        IEnumerable<Category> AllCategoriesWithDepartment(int pageNumber, int pageSize);
        Task<IQueryable<Item>> GetCategoryItems(Category category);
        Task<Category> AddCategory(Category data, List<int> DepartmentsIds);
        Task<Category> UpdateCategory(Category data, List<int> DepartmentsIds);
        Task<List<int>> GetCategoryIDs<T>() where T : Item;
    }
}
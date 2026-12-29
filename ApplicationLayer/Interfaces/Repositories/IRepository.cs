using System.Linq.Expressions;

namespace DomainLayer.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetById(int id);
        Task<T> GetByPredicate(Expression<Func<T, bool>> match);
        Task<T> GetByPredicate(Expression<Func<T, bool>> match, string dependencyName);
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAll(string dependencyName);
        Task<IEnumerable<T>> GetAll(int pageNumber, int pageSize);
        Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match);
        Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match, string dependencyName);
        Task<IEnumerable<T>> GetAllByPredicate(int pageNumber, int pageSize, Expression<Func<T, bool>> match);
        Task<IEnumerable<T>> GetAllByPredicate(int pageNumber, int pageSize, Expression<Func<T, bool>> match, string dependencyName);
        Task<T> Add(T entity);
        Task<IEnumerable<T>> Add(IEnumerable<T> entities);
        T Update(T entity);
        T Delete(T entity);
        IEnumerable<T> Delete(IEnumerable<T> entities);
    }
}
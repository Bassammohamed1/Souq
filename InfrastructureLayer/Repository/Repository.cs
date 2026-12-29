using DomainLayer.Interfaces;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InfrastructureLayer.Repository
{
    public class Repository<T>(AppDbContext context) : IRepository<T> where T : class
    {
        private readonly AppDbContext _context = context;

        public async Task<T> GetById(int id)
        {
            IQueryable<T> query = _context.Set<T>();

            var navCategory = _context.Model
                .FindEntityType(typeof(T))?
                .FindNavigation("Category");

            if (navCategory != null)
            {
                query = query.AsSplitQuery().Include("Category");
            }

            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "ID") == id);
        }

        public async Task<T> GetByPredicate(Expression<Func<T, bool>> match)
        {
            IQueryable<T> query = _context.Set<T>();

            var navCategory = _context.Model
               .FindEntityType(typeof(T))?
               .FindNavigation("Category");

            if (navCategory != null)
            {
                query = query.AsSplitQuery().Include("Category");
            }

            return await query.FirstOrDefaultAsync(match);
        }

        public async Task<T> GetByPredicate(Expression<Func<T, bool>> match, string dependencyName)
        {
            IQueryable<T> query = _context.Set<T>();

            var navCategory = _context.Model
               .FindEntityType(typeof(T))?
               .FindNavigation("Category");

            if (navCategory != null)
            {
                query = query.AsSplitQuery().Include("Category");
            }

            return await query.Include(dependencyName).FirstOrDefaultAsync(match);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();

            var navCategory = _context.Model
                .FindEntityType(typeof(T))?
                .FindNavigation("Category");

            if (navCategory != null)
            {
                query = query.AsNoTracking().AsSplitQuery().Include("Category");
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAll(string dependencyName)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();

            var navCategory = _context.Model
                .FindEntityType(typeof(T))?
                .FindNavigation("Category");

            if (navCategory != null)
            {
                query = query.AsNoTracking().AsSplitQuery().Include("Category");
            }

            return await query.AsNoTracking().Include(dependencyName).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAll(int pageNumber, int pageSize)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();

            var navCategory = _context.Model
                .FindEntityType(typeof(T))?
                .FindNavigation("Category");

            if (navCategory != null)
            {
                query = query.AsNoTracking().AsSplitQuery().Include("Category");
            }

            return await query.AsNoTracking().Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match)
        {
            var navCategory = _context.Model.FindEntityType(typeof(T))?.FindNavigation("Category");

            if (navCategory != null)
                return await _context.Set<T>().AsNoTracking().AsSplitQuery().Include("Category").Where(match).ToListAsync();

            else
                return await _context.Set<T>().AsNoTracking().Where(match).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match, string dependencyName)
        {
            return await _context.Set<T>().AsNoTracking()
                .Where(match).Include(dependencyName).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByPredicate(int pageNumber, int pageSize, Expression<Func<T, bool>> match)
        {
            var navCategory = _context.Model.FindEntityType(typeof(T))?.FindNavigation("Category");

            if (navCategory != null)
                return await _context.Set<T>().AsNoTracking().AsSplitQuery().Include("Category").Where(match)
                     .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            else
                return await _context.Set<T>().AsNoTracking().Where(match)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByPredicate(int pageNumber, int pageSize, Expression<Func<T, bool>> match, string dependencyName)
        {
            return await _context.Set<T>().AsNoTracking().Where(match).Include(dependencyName)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<T> Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);

            return entity;
        }

        public async Task<IEnumerable<T>> Add(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);

            return entities;
        }

        public T Update(T entity)
        {
            _context.Set<T>().Update(entity);

            return entity;
        }

        public T Delete(T entity)
        {
            _context.Set<T>().Remove(entity);

            return entity;
        }

        public IEnumerable<T> Delete(IEnumerable<T> entities)
        {
            _context.Set<T>().RemoveRange(entities);

            return entities;
        }
    }
}
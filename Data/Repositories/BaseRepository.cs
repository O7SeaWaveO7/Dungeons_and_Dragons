using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using D_DWeb.Data.Repositories.Interfaces;
using D_DWeb.Data.Entities;

namespace D_DWeb.Data.Repositories
{
    /// <summary>
    /// The Generic repository which all others will inherit from. Contains generic methods which
    /// are common across all repositories.
    /// This code is based on the template suggested by Tom Dykstra in his Microsoft Learn article
    /// "Implementing the Repository and Unit of Work Patterns in an ASP.NET MVC Application."
    /// </summary>
    /// <see cref="https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-ef-5-using-mvc-4/implementing-the-repository-and-unit-of-work-patterns-in-an-asp-net-mvc-application#the-repository-and-unit-of-work-patterns"/>
    /// <typeparam name="T"></typeparam>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        internal readonly ApplicationDbContext _db;
        internal readonly DbSet<T> _dbSet;

        public BaseRepository(ApplicationDbContext db)
        {
            _db = db;
            _dbSet = _db.Set<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAsync(
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        string includeProperties = "")
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(
                         new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return await orderBy(query).ToListAsync();
            }
            else
            {
                return await query.ToListAsync();
            }
        }

        //public virtual async Task<IEnumerable<T>> GetPaginatedAsync(
        //    int pageNumber = 1,
        //    int pageSize = 10,
        //    Expression<Func<T, bool>> filter = null,
        //    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        //    string includeProperties = "")
        //{
        //    IQueryable<T> query = _dbSet;

        //    if (filter != null)
        //    {
        //        query = query.Where(filter);
        //    }

        //    foreach (var includeProperty in includeProperties.Split(
        //                 new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        //    {
        //        query = query.Include(includeProperty);
        //    }

        //    if (orderBy != null)
        //    {
        //        query = orderBy(query);
        //    }

        //    return await PaginatedList<T>.CreateAsync(query, pageNumber, pageSize);
        //}

        public virtual async Task<IEnumerable<T>> GetSortedAndPaginatedAsync(
            int pageNumber = 1,
            int pageSize = 10,
            Expression<Func<T, bool>> filter = null,
            string includeProperties = "",
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null
        ) {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(
                         new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return await PaginatedList<T>.CreateAsync(query, pageNumber, pageSize);
        }


        public virtual Task<T?> GetByIDAsync(object id)
        {
            return _dbSet.FindAsync(id).AsTask();
        }

        public virtual Task InsertAsync(T entity)
        {
            return _dbSet.AddAsync(entity).AsTask();
        }

        public virtual async Task DeleteAsync(object id)
        {
            T entityToDelete = await _dbSet.FindAsync(id);
            Delete(entityToDelete);
        }

        public virtual void Delete(T entityToDelete)
        {
            if (_db.Entry(entityToDelete).State == EntityState.Detached)
            {
                _dbSet.Attach(entityToDelete);
            }
            _dbSet.Remove(entityToDelete);
        }

        public virtual void Update(T entityToUpdate)
        {
            _dbSet.Attach(entityToUpdate);
            _db.Entry(entityToUpdate).State = EntityState.Modified;
        }
        public virtual async Task UpdateAsync(T entityToUpdate)
        {
            // Check if entity is already being tracked
            var existingEntry = _db.ChangeTracker.Entries<T>()
                .FirstOrDefault(e => e.Entity == entityToUpdate);

            if (existingEntry == null)
            {
                // Entity not tracked, attach it
                _dbSet.Attach(entityToUpdate);
                _db.Entry(entityToUpdate).State = EntityState.Modified;
            }
            else
            {
                // Entity already tracked, just mark as modified
                existingEntry.State = EntityState.Modified;
            }

            await Task.CompletedTask;
        }

        public async Task<bool> SaveAllAsync()
        {
            return await _db.SaveChangesAsync() > 0;
        }
    }
}

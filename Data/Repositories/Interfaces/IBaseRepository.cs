using System.Linq.Expressions;

namespace D_DWeb.Data.Repositories.Interfaces
{
    public interface IBaseRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "");
       
        //Task<IEnumerable<T>> GetPaginatedAsync(
        //    int pageNumber = 1,
        //    int pageSize = 10,
        //    Expression<Func<T, bool>> filter = null,
        //    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        //    string includeProperties = "");

        Task<IEnumerable<T>> GetSortedAndPaginatedAsync(
            int pageNumber = 1,
            int pageSize = 10,
            Expression<Func<T, bool>> filter = null,
            string includeProperties = "",
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null
        );

        Task<T?> GetByIDAsync(object id);
        Task InsertAsync(T entity);
        Task DeleteAsync(object id);
        void Delete(T entityToDelete);
        void Update(T entityToUpdate);
        Task UpdateAsync(T entityToUpdate);
        Task<bool> SaveAllAsync();
    }
}

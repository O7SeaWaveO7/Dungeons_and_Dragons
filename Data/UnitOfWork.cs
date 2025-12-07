using D_DWeb.Data.Repositories.Helpers;
using Dutch_Treat.Data.Repositories.Helpers;

namespace D_DWeb.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _context;
        private readonly IRepositoryProvider _repositoryProvider;

        public UnitOfWork(ApplicationDbContext context, IRepositoryProvider repositoryProvider)
        {
            _context = context;
            _repositoryProvider = repositoryProvider;
        }

        /// <summary>
        /// Get any repository by its interface type
        /// Example: var monsterRepo = _unitOfWork.GetRepository<IDndMonsterRepository>();
        /// </summary>
        public T GetRepository<T>() where T : class
        {
            return _repositoryProvider.GetRepository<T>();
        }

        /// <summary>
        /// Save all changes across all repositories
        /// </summary>
        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        private bool _disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
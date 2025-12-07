using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;

namespace D_DWeb.Data.Repositories.Helpers
{
    public class RepositoryFactories
    {
        private readonly IDictionary<Type, Func<ApplicationDbContext, object>> _repositoryFactories;

        private IDictionary<Type, Func<ApplicationDbContext, object>> GetDndFactories()
        {
            return new Dictionary<Type, Func<ApplicationDbContext, object>>
            {
                // Specific repository registrations
                {typeof(IBaseRepository<Monster>),
                    dbContext => new MonsterRepository(dbContext) },

                {typeof(IBaseRepository<Spells>),
                    dbContext => new SpellsRepository(dbContext) },

                {typeof(IBaseRepository<Classes>),
                    dbContext => new ClassesRepository(dbContext) },
            };
        }

        public RepositoryFactories()
        {
            _repositoryFactories = GetDndFactories();
        }

        public Func<ApplicationDbContext, object>? GetRepositoryFactory<T>()
        {
            Func<ApplicationDbContext, object>? factory;
            _repositoryFactories.TryGetValue(typeof(T), out factory);
            return factory;
        }

        public Func<ApplicationDbContext, object> GetRepositoryFactoryForEntityType<T>() where T : class
        {
            return GetRepositoryFactory<T>() ?? DefaultEntityRepositoryFactory<T>();
        }

        protected virtual Func<ApplicationDbContext, object> DefaultEntityRepositoryFactory<T>() where T : class
        {
            return dbContext => new BaseRepository<T>(dbContext);
        }
    }
}
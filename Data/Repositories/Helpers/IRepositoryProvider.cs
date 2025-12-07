using D_DWeb.Data;
using D_DWeb.Data.Repositories.Interfaces;

namespace Dutch_Treat.Data.Repositories.Helpers
{
    public interface IRepositoryProvider
    {
        ApplicationDbContext DbContext { get; set; }
        IBaseRepository<T>? GetRepositoryForEntityType<T>() where T : class;
        T GetRepository<T>(Func<ApplicationDbContext, object>? factory = null) where T : class;
        void SetRepository<T>(T repository) where T : class;
    }
}

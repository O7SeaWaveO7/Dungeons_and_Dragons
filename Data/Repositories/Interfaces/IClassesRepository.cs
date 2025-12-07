using D_DWeb.Data.Entities;

namespace D_DWeb.Data.Repositories.Interfaces
{
    public interface IClassesRepository : IBaseRepository<Classes>
    {
        Task<IEnumerable<Classes>> GetAllClasses();
    }
}

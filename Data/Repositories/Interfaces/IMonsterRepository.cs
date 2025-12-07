using D_DWeb.Data.Entities;

namespace D_DWeb.Data.Repositories.Interfaces
{
    public interface IMonsterRepository : IBaseRepository<Monster>
    {
        Task<IEnumerable<Monster>> GetDragons();
        Task<IEnumerable<Monster>> GetAll();
    }
}

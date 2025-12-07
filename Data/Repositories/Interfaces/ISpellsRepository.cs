using D_DWeb.Data.Entities;

namespace D_DWeb.Data.Repositories.Interfaces
{
    public interface ISpellsRepository : IBaseRepository<Spells>
    {
        Task<IEnumerable<Spells>> GetAllSpells();
    }
}

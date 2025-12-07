using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Serilog;

namespace D_DWeb.Data.Repositories
{
    public class SpellsRepository : BaseRepository<Spells>, ISpellsRepository
    {
        public SpellsRepository(ApplicationDbContext db) : base(db)
        {
        }
        public Task<IEnumerable<Spells>> GetAllSpells()
        {
            Log.Information("Getting All Spells");
            return GetAsync();
        }
    }
}

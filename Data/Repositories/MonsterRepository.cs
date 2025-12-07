using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace D_DWeb.Data.Repositories
{
    public class MonsterRepository : BaseRepository<Monster>, IMonsterRepository
    {
        public MonsterRepository(ApplicationDbContext db) : base(db)
        {
        }

        public Task<IEnumerable<Monster>> GetDragons()
        {
            Log.Information("Getting Dragons");
            // Use EF.Functions.Like for SQL-compatible case-insensitive search
            return GetAsync((m) => EF.Functions.Like(m.Name, "%dragon%"));
        }

        public Task<IEnumerable<Monster>> GetAll()
        {
            Log.Information("Getting all Monsters.");
            return GetAsync();
        }
    }
}
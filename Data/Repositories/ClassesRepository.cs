using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Serilog;

namespace D_DWeb.Data.Repositories
{
    public class ClassesRepository : BaseRepository<Classes>, IClassesRepository
    {
        public ClassesRepository(ApplicationDbContext db) : base(db) { 
            
        }
        public Task<IEnumerable<Classes>> GetAllClasses()
        {
            Log.Information("Getting All Classes");
            return GetAsync();  
        }
    }
}


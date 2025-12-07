using D_DWeb.Data.Repositories;

namespace D_DWeb.Data
{
    public interface IUnitOfWork : IDisposable
    {
        T GetRepository<T>() where T : class; 
        //MonsterRepository MonsterRepository { get; }
        //SpellsRepository SpellRepository { get; }
        //ClassesRepository ClassRepository { get; }
    }
}
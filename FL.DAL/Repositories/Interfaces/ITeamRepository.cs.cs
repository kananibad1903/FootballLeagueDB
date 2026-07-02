
using FL.DAL.Entities.FL.DAL.Entities;

namespace FL.DAL.Repositories.Interfaces
{
    public interface ITeamRepository : IGenericRepository<Team>
    {
        
        bool IsNameUnique(string name);
        bool IsCodeUnique(int code);
        Team? GetByCode(int code);
    }
}
using FL.DAL.Entities;

namespace FL.DAL.Repositories.Interfaces
{
    public interface IPlayerRepository : IGenericRepository<Player>
    {
        
        bool IsJerseyNumberUnique(int teamId, int jerseyNumber);
        List<Player> GetPlayersByTeam(int teamId);
    }
}
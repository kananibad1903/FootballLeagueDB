using FL.DAL.Entities;

namespace FL.DAL.Repositories.Interfaces
{
    public interface IMatchRepository : IGenericRepository<Match>
    {
        List<Match> GetMatchesByWeek(int weekNumber);
        List<Match> GetMatchesByTeam(int teamId);
    }
}
using FL.DAL.Entities;

namespace FL.BLL.Services.Interfaces
{
    public interface IMatchService
    {
        List<Match> GetAllMatches();
        Match? GetMatchById(int id);
        List<Match> GetMatchesByWeek(int weekNumber);
        void AddMatch(Match match, List<MatchGoal> goals);
        void UpdateMatch(Match match);
        void DeleteMatch(int id);
    }
}

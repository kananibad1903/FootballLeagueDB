using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;

namespace FL.BLL.Services.Implementations
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IPlayerRepository _playerRepository;

        public MatchService(
            IMatchRepository matchRepository,
            ITeamRepository teamRepository,
            IPlayerRepository playerRepository)
        {
            _matchRepository = matchRepository;
            _teamRepository = teamRepository;
            _playerRepository = playerRepository;
        }

        public List<Match> GetAllMatches()
        {
            return _matchRepository.GetAll();
        }

        public Match? GetMatchById(int id)
        {
            return _matchRepository.GetById(id);
        }

        public List<Match> GetMatchesByWeek(int weekNumber)
        {
            return _matchRepository.GetMatchesByWeek(weekNumber);
        }

        public void AddMatch(Match match, List<MatchGoal> goals)
        {
            
            if (match.HomeTeamId == match.AwayTeamId)
                throw new Exception("Ev sahibi və qonaq eyni komanda ola bilməz.");

            var homeTeam = _teamRepository.GetById(match.HomeTeamId)
                ?? throw new Exception("Ev sahibi komanda tapılmadı.");

            var awayTeam = _teamRepository.GetById(match.AwayTeamId)
                ?? throw new Exception("Qonaq komanda tapılmadı.");

            int homeGoalsFromPlayers = goals
                .Where(g => _playerRepository.GetById(g.PlayerId)?.TeamId == match.HomeTeamId)
                .Sum(g => g.GoalCount);

            int awayGoalsFromPlayers = goals
                .Where(g => _playerRepository.GetById(g.PlayerId)?.TeamId == match.AwayTeamId)
                .Sum(g => g.GoalCount);

            if (homeGoalsFromPlayers != match.HomeGoals)
                throw new Exception("Ev sahibi futbolçuların qollarının cəmi uyğun deyil.");

            if (awayGoalsFromPlayers != match.AwayGoals)
                throw new Exception("Qonaq futbolçuların qollarının cəmi uyğun deyil.");

            
            match.Goals = goals;
            _matchRepository.Add(match);
            _matchRepository.Save();

            
            if (match.HomeGoals > match.AwayGoals)
            {
                
                homeTeam.Wins++;
                awayTeam.Losses++;
            }
            else if (match.HomeGoals < match.AwayGoals)
            {
                
                awayTeam.Wins++;
                homeTeam.Losses++;
            }
            else
            {
               
                homeTeam.Draws++;
                awayTeam.Draws++;
            }

            homeTeam.GoalScored += match.HomeGoals;
            homeTeam.GoalConceded += match.AwayGoals;
            awayTeam.GoalScored += match.AwayGoals;
            awayTeam.GoalConceded += match.HomeGoals;

            _teamRepository.Update(homeTeam);
            _teamRepository.Update(awayTeam);
            _teamRepository.Save();

           
            foreach (var goal in goals)
            {
                var player = _playerRepository.GetById(goal.PlayerId);
                if (player != null)
                {
                    player.GoalsScored += goal.GoalCount;
                    _playerRepository.Update(player);
                }
            }
            _playerRepository.Save();
        }

        public void UpdateMatch(Match match)
        {
            var existing = _matchRepository.GetById(match.Id);
            if (existing == null)
                throw new Exception("Oyun tapılmadı.");

            _matchRepository.Update(match);
            _matchRepository.Save();
        }

        public void DeleteMatch(int id)
        {
            var existing = _matchRepository.GetById(id);
            if (existing == null)
                throw new Exception("Oyun tapılmadı.");

            _matchRepository.Delete(id);
            _matchRepository.Save();
        }
    }
}

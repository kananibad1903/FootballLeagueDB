using FL.DAL.Data;
using FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FL.DAL.Repositories.Implementations
{
    public class MatchRepository : GenericRepository<Match>, IMatchRepository
    {
        public MatchRepository(AppDbContext context) : base(context)
        {
        }

        public List<Match> GetMatchesByWeek(int weekNumber)
        {
            return _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Goals)
                    .ThenInclude(g => g.Player)
                .Where(m => m.WeekNumber == weekNumber)
                .ToList();
        }

        public List<Match> GetMatchesByTeam(int teamId)
        {
            return _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Goals)
                    .ThenInclude(g => g.Player)
                .Where(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId)
                .ToList();
        }

        public override List<Match> GetAll()
        {
            return _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Goals)
                    .ThenInclude(g => g.Player)
                .ToList();
        }

        public override Match? GetById(int id)
        {
            return _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Goals)
                    .ThenInclude(g => g.Player)
                .FirstOrDefault(m => m.Id == id);
        }
    }
}
using FL.DAL.Data;
using FL.DAL.Entities;
using FL.DAL.Entities.FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FL.DAL.Repositories.Implementations
{
    public class TeamRepository : GenericRepository<Team>, ITeamRepository
    {
        public TeamRepository(AppDbContext context) : base(context)
        {
        }

        public bool IsNameUnique(string name)
        {
            return !_context.Teams.Any(t => t.Name == name);
        }

        public bool IsCodeUnique(int code)
        {
            return !_context.Teams.Any(t => t.Code == code);
        }

        public Team? GetByCode(int code)
        {
            return _context.Teams
                .Include(t => t.Stadium)
                .Include(t => t.Players)
                .FirstOrDefault(t => t.Code == code);
        }

        public override List<Team> GetAll()
        {
            return _context.Teams
                .Include(t => t.Stadium)
                .Include(t => t.Players)
                .ToList();
        }

        public override Team? GetById(int id)
        {
            return _context.Teams
                .Include(t => t.Stadium)
                .Include(t => t.Players)
                .FirstOrDefault(t => t.Id == id);
        }
    }
}
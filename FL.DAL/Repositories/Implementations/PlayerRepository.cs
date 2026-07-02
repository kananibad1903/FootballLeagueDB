using System;
using FL.DAL.Data;
using FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FL.DAL.Repositories.Implementations
{
    public class PlayerRepository : GenericRepository<Player>, IPlayerRepository
    {
        public PlayerRepository(AppDbContext context) : base(context)
        {
        }

        public bool IsJerseyNumberUnique(int teamId, int jerseyNumber)
        {
            return !_context.Players
                .Any(p => p.TeamId == teamId && p.JerseyNumber == jerseyNumber);
        }

        public List<Player> GetPlayersByTeam(int teamId)
        {
            return _context.Players
                .Include(p => p.Team)
                .Where(p => p.TeamId == teamId)
                .ToList();
        }

        public override List<Player> GetAll()
        {
            return _context.Players
                .Include(p => p.Team)
                .ToList();
        }

        public override Player? GetById(int id)
        {
            return _context.Players
                .Include(p => p.Team)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}
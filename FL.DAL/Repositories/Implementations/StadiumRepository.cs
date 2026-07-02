using FL.DAL.Data;
using FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FL.DAL.Repositories.Implementations
{
    public class StadiumRepository : GenericRepository<Stadium>, IStadiumRepository
    {
        public StadiumRepository(AppDbContext context) : base(context)
        {
        }

        public Stadium? GetByName(string name)
        {
            return _context.Stadiums
                .Include(s => s.Teams)
                .FirstOrDefault(s => s.Name == name);
        }

        public override List<Stadium> GetAll()
        {
            return _context.Stadiums
                .Include(s => s.Teams)
                .ToList();
        }

        public override Stadium? GetById(int id)
        {
            return _context.Stadiums
                .Include(s => s.Teams)
                .FirstOrDefault(s => s.Id == id);
        }
    }
}
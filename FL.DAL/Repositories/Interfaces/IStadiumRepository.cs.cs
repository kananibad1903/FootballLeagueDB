using FL.DAL.Entities;

namespace FL.DAL.Repositories.Interfaces
{
    public interface IStadiumRepository : IGenericRepository<Stadium>
    {
        Stadium? GetByName(string name);
    }
}
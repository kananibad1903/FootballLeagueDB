using FL.DAL.Entities;

namespace FL.BLL.Services.Interfaces
{
    public interface IStadiumService
    {
        List<Stadium> GetAllStadiums();
        Stadium? GetStadiumById(int id);
        void AddStadium(Stadium stadium);
        void UpdateStadium(Stadium stadium);
        void DeleteStadium(int id);
    }
}

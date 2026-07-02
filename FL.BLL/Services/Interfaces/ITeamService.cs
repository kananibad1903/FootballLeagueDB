using FL.DAL.Entities;
using FL.DAL.Entities.FL.DAL.Entities;

namespace FL.BLL.Services.Interfaces
{
    public interface ITeamService
    {
        List<Team> GetAllTeams();
        Team? GetTeamById(int id);
        void AddTeam(Team team);
        void UpdateTeam(Team team);
        void DeleteTeam(int id);
    }
}

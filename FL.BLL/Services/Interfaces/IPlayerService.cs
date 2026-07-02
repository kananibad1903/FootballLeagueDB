using FL.DAL.Entities;

namespace FL.BLL.Services.Interfaces
{
    public interface IPlayerService
    {
        List<Player> GetAllPlayers();
        Player? GetPlayerById(int id);
        List<Player> GetPlayersByTeam(int teamId);
        void AddPlayer(Player player);
        void UpdatePlayer(Player player);
        void DeletePlayer(int id);
    }
}

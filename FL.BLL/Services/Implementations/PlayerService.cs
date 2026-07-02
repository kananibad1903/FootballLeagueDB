using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;

namespace FL.BLL.Services.Implementations
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepository;

        public PlayerService(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
        }

        public List<Player> GetAllPlayers()
        {
            return _playerRepository.GetAll();
        }

        public Player? GetPlayerById(int id)
        {
            return _playerRepository.GetById(id);
        }

        public List<Player> GetPlayersByTeam(int teamId)
        {
            return _playerRepository.GetPlayersByTeam(teamId);
        }

        public void AddPlayer(Player player)
        {
            if (string.IsNullOrWhiteSpace(player.FullName))
                throw new Exception("Futbolçunun adı boş ola bilməz.");

           
            if (!_playerRepository.IsJerseyNumberUnique(player.TeamId, player.JerseyNumber))
                throw new Exception($"Bu komandada {player.JerseyNumber} nömrəli forma artıq mövcuddur.");

            player.GoalsScored = 0;

            _playerRepository.Add(player);
            _playerRepository.Save();
        }

        public void UpdatePlayer(Player player)
        {
            var existing = _playerRepository.GetById(player.Id);
            if (existing == null)
                throw new Exception("Futbolçu tapılmadı.");

            if (string.IsNullOrWhiteSpace(player.FullName))
                throw new Exception("Futbolçunun adı boş ola bilməz.");

            
            if (existing.JerseyNumber != player.JerseyNumber || existing.TeamId != player.TeamId)
            {
                if (!_playerRepository.IsJerseyNumberUnique(player.TeamId, player.JerseyNumber))
                    throw new Exception($"Bu komandada {player.JerseyNumber} nömrəli forma artıq mövcuddur.");
            }

            _playerRepository.Update(player);
            _playerRepository.Save();
        }

        public void DeletePlayer(int id)
        {
            var existing = _playerRepository.GetById(id);
            if (existing == null)
                throw new Exception("Futbolçu tapılmadı.");

            _playerRepository.Delete(id);
            _playerRepository.Save();
        }
    }
}

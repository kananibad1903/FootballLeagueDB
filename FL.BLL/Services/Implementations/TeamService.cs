using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.DAL.Entities.FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;

namespace FL.BLL.Services.Implementations
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public List<Team> GetAllTeams()
        {
            return _teamRepository.GetAll();
        }

        public Team? GetTeamById(int id)
        {
            return _teamRepository.GetById(id);
        }

        public void AddTeam(Team team)
        {
            
            if (!_teamRepository.IsNameUnique(team.Name))
                throw new Exception($"'{team.Name}' adlı komanda artıq mövcuddur.");

            
            if (team.Code < 1 || team.Code > 99)
                throw new Exception("Komanda kodu 1 ilə 99 arasında olmalıdır.");

            if (!_teamRepository.IsCodeUnique(team.Code))
                throw new Exception($"'{team.Code}' kodlu komanda artıq mövcuddur.");

          
            team.Wins = 0;
            team.Draws = 0;
            team.Losses = 0;
            team.GoalScored = 0;
            team.GoalConceded = 0;

            _teamRepository.Add(team);
            _teamRepository.Save();
        }

        public void UpdateTeam(Team team)
        {
            var existing = _teamRepository.GetById(team.Id);
            if (existing == null)
                throw new Exception("Komanda tapılmadı.");

            
            if (existing.Name != team.Name && !_teamRepository.IsNameUnique(team.Name))
                throw new Exception($"'{team.Name}' adlı komanda artıq mövcuddur.");

           
            if (existing.Code != team.Code)
            {
                if (team.Code < 1 || team.Code > 99)
                    throw new Exception("Komanda kodu 1 ilə 99 arasında olmalıdır.");

                if (!_teamRepository.IsCodeUnique(team.Code))
                    throw new Exception($"'{team.Code}' kodlu komanda artıq mövcuddur.");
            }

            _teamRepository.Update(team);
            _teamRepository.Save();
        }

        public void DeleteTeam(int id)
        {
            var existing = _teamRepository.GetById(id);
            if (existing == null)
                throw new Exception("Komanda tapılmadı.");

            _teamRepository.Delete(id);
            _teamRepository.Save();
        }
    }
}

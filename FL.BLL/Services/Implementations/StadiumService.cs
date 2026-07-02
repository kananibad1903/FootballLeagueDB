using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.DAL.Repositories.Interfaces;

namespace FL.BLL.Services.Implementations
{
    public class StadiumService : IStadiumService
    {
        private readonly IStadiumRepository _stadiumRepository;

        public StadiumService(IStadiumRepository stadiumRepository)
        {
            _stadiumRepository = stadiumRepository;
        }

        public List<Stadium> GetAllStadiums()
        {
            return _stadiumRepository.GetAll();
        }

        public Stadium? GetStadiumById(int id)
        {
            return _stadiumRepository.GetById(id);
        }

        public void AddStadium(Stadium stadium)
        {
            
            if (string.IsNullOrWhiteSpace(stadium.Name))
                throw new Exception("Stadion adı boş ola bilməz.");

            if (stadium.Name.Length > 100)
                throw new Exception("Stadion adı maksimum 100 simvol ola bilər.");

            if (stadium.Capacity <= 0)
                throw new Exception("Stadion tutumu 0-dan böyük olmalıdır.");

            _stadiumRepository.Add(stadium);
            _stadiumRepository.Save();
        }

        public void UpdateStadium(Stadium stadium)
        {
            var existing = _stadiumRepository.GetById(stadium.Id);
            if (existing == null)
                throw new Exception("Stadion tapılmadı.");

            if (string.IsNullOrWhiteSpace(stadium.Name))
                throw new Exception("Stadion adı boş ola bilməz.");

            if (stadium.Name.Length > 100)
                throw new Exception("Stadion adı maksimum 100 simvol ola bilər.");

            if (stadium.Capacity <= 0)
                throw new Exception("Stadion tutumu 0-dan böyük olmalıdır.");

            _stadiumRepository.Update(stadium);
            _stadiumRepository.Save();
        }

        public void DeleteStadium(int id)
        {
            var existing = _stadiumRepository.GetById(id);
            if (existing == null)
                throw new Exception("Stadion tapılmadı.");

            _stadiumRepository.Delete(id);
            _stadiumRepository.Save();
        }
    }
}

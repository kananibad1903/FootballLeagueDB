using FL.BLL.Services.Interfaces;
using FL.BLL.Services.Implementations;
using FL.DAL.Entities;
namespace FL.UI.Menus
{
    public class StadiumMenu
    {
        private readonly IStadiumService _stadiumService;

        public StadiumMenu(IStadiumService stadiumService)
        {
            _stadiumService = stadiumService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║          STADİONLAR               ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Bütün stadionları göstər     ║");
                Console.WriteLine("║  2. Stadion əlavə et             ║");
                Console.WriteLine("║  3. Stadion yenilə               ║");
                Console.WriteLine("║  4. Stadion sil                  ║");
                Console.WriteLine("║  0. Geri                         ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                switch (Console.ReadLine())
                {
                    case "1": GetAllStadiums(); break;
                    case "2": AddStadium(); break;
                    case "3": UpdateStadium(); break;
                    case "4": DeleteStadium(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void GetAllStadiums()
        {
            Console.Clear();
            Console.WriteLine("=== STADİONLAR ===\n");
            var stadiums = _stadiumService.GetAllStadiums();

            if (!stadiums.Any())
            {
                Console.WriteLine("Heç bir stadion tapılmadı.");
            }
            else
            {
                Console.WriteLine($"{"ID",-5} {"Ad",-30} {"Tutum",-10}");
                Console.WriteLine(new string('-', 50));
                foreach (var s in stadiums)
                    Console.WriteLine($"{s.Id,-5} {s.Name,-30} {s.Capacity,-10}");
            }

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

        private void AddStadium()
        {
            Console.Clear();
            Console.WriteLine("=== STADİON ƏLAVƏ ET ===\n");

            Console.Write("Stadion adı (max 100 simvol): ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Tutum: ");
            if (!int.TryParse(Console.ReadLine(), out int capacity))
            {
                Console.WriteLine("Yanlış tutum formatı."); Console.ReadLine(); return;
            }

            try
            {
                _stadiumService.AddStadium(new Stadium { Name = name, Capacity = capacity });
                Console.WriteLine("\nStadion uğurla əlavə edildi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void UpdateStadium()
        {
            Console.Clear();
            Console.WriteLine("=== STADİON YENİLƏ ===\n");

            GetAllStadiums();

            Console.Write("Yeniləmək istədiyiniz stadionun ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            var stadium = _stadiumService.GetStadiumById(id);
            if (stadium == null)
            {
                Console.WriteLine("Stadion tapılmadı."); Console.ReadLine(); return;
            }

            Console.Write($"Yeni ad ({stadium.Name}): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) stadium.Name = name;

            Console.Write($"Yeni tutum ({stadium.Capacity}): ");
            var capInput = Console.ReadLine();
            if (int.TryParse(capInput, out int newCap)) stadium.Capacity = newCap;

            try
            {
                _stadiumService.UpdateStadium(stadium);
                Console.WriteLine("\nStadion uğurla yeniləndi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void DeleteStadium()
        {
            Console.Clear();
            Console.WriteLine("=== STADİON SİL ===\n");

            GetAllStadiums();

            Console.Write("Silmək istədiyiniz stadionun ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Əminsiniz? (b/x): ");
            if (Console.ReadLine()?.ToLower() != "b") return;

            try
            {
                _stadiumService.DeleteStadium(id);
                Console.WriteLine("\nStadion uğurla silindi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}

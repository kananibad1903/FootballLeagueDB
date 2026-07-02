
using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.DAL.Entities.FL.DAL.Entities;


namespace FL.UI.Menus
{
    public class TeamMenu
    {
        private readonly ITeamService _teamService;
        private readonly IStadiumService _stadiumService;

        public TeamMenu(ITeamService teamService, IStadiumService stadiumService)
        {
            _teamService = teamService;
            _stadiumService = stadiumService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║          KOMANDALAR               ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Bütün komandaları göstər     ║");
                Console.WriteLine("║  2. Komanda əlavə et             ║");
                Console.WriteLine("║  3. Komanda yenilə               ║");
                Console.WriteLine("║  4. Komanda sil                  ║");
                Console.WriteLine("║  0. Geri                         ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": GetAllTeams(); break;
                    case "2": AddTeam(); break;
                    case "3": UpdateTeam(); break;
                    case "4": DeleteTeam(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void GetAllTeams()
        {
            Console.Clear();
            Console.WriteLine("=== KOMANDALAR ===\n");
            var teams = _teamService.GetAllTeams();

            if (!teams.Any())
            {
                Console.WriteLine("Heç bir komanda tapılmadı.");
            }
            else
            {
                Console.WriteLine($"{"ID",-5} {"Ad",-20} {"Kod",-5} {"Stadion",-20} {"O",-4} {"G",-4} {"H",-4} {"M",-4} {"AQ",-5} {"YQ",-5} {"X",-5}");
                Console.WriteLine(new string('-', 80));
                foreach (var t in teams)
                {
                    int played = t.Wins + t.Draws + t.Losses;
                    int points = t.Wins * 3 + t.Draws;
                    Console.WriteLine($"{t.Id,-5} {t.Name,-20} {t.Code,-5} {t.Stadium?.Name ?? "-",-20} {played,-4} {t.Wins,-4} {t.Draws,-4} {t.Losses,-4} {t.GoalScored,-5} {t.GoalConceded,-5} {points,-5}");
                }
            }

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

        private void AddTeam()
        {
            Console.Clear();
            Console.WriteLine("=== KOMANDA ƏLAVƏ ET ===\n");

   
            var stadiums = _stadiumService.GetAllStadiums();
            if (!stadiums.Any())
            {
                Console.WriteLine("Əvvəlcə ən azı bir stadion əlavə edin!");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Mövcud stadionlar:");
            foreach (var s in stadiums)
                Console.WriteLine($"  {s.Id}. {s.Name}");

            Console.Write("\nKomanda adı: ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Komanda kodu (1-99): ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Yanlış kod formatı."); Console.ReadLine(); return;
            }

            Console.Write("Stadion ID: ");
            if (!int.TryParse(Console.ReadLine(), out int stadiumId))
            {
                Console.WriteLine("Yanlış ID formatı."); Console.ReadLine(); return;
            }

            try
            {
                var team = new Team
                {
                    Name = name,
                    Code = code,
                    StadiumId = stadiumId
                };
                _teamService.AddTeam(team);
                Console.WriteLine("\nKomanda uğurla əlavə edildi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void UpdateTeam()
        {
            Console.Clear();
            Console.WriteLine("=== KOMANDA YENİLƏ ===\n");

            GetAllTeams();

            Console.Write("Yeniləmək istədiyiniz komandanın ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            var team = _teamService.GetTeamById(id);
            if (team == null)
            {
                Console.WriteLine("Komanda tapılmadı."); Console.ReadLine(); return;
            }

            Console.Write($"Yeni ad ({team.Name}): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) team.Name = name;

            Console.Write($"Yeni kod ({team.Code}): ");
            var codeInput = Console.ReadLine();
            if (int.TryParse(codeInput, out int newCode)) team.Code = newCode;

            try
            {
                _teamService.UpdateTeam(team);
                Console.WriteLine("\nKomanda uğurla yeniləndi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void DeleteTeam()
        {
            Console.Clear();
            Console.WriteLine("=== KOMANDA SİL ===\n");

            GetAllTeams();

            Console.Write("Silmək istədiyiniz komandanın ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Əminsiniz? (b/x): ");
            if (Console.ReadLine()?.ToLower() != "b") return;

            try
            {
                _teamService.DeleteTeam(id);
                Console.WriteLine("\nKomanda uğurla silindi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}

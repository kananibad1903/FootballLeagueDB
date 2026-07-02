
using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.BLL.Services.Interfaces;
using FL.BLL.Services.Implementations;
namespace FL.UI.Menus
{
    public class PlayerMenu
    {
        private readonly IPlayerService _playerService;
        private readonly ITeamService _teamService;

        public PlayerMenu(IPlayerService playerService, ITeamService teamService)
        {
            _playerService = playerService;
            _teamService = teamService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║          FUTBOLÇULAR              ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Bütün futbolçuları göstər    ║");
                Console.WriteLine("║  2. Komanda üzrə göstər          ║");
                Console.WriteLine("║  3. Futbolçu əlavə et            ║");
                Console.WriteLine("║  4. Futbolçu yenilə              ║");
                Console.WriteLine("║  5. Futbolçu sil                 ║");
                Console.WriteLine("║  0. Geri                         ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                switch (Console.ReadLine())
                {
                    case "1": GetAllPlayers(); break;
                    case "2": GetPlayersByTeam(); break;
                    case "3": AddPlayer(); break;
                    case "4": UpdatePlayer(); break;
                    case "5": DeletePlayer(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void PrintPlayers(List<Player> players)
        {
            if (!players.Any())
            {
                Console.WriteLine("Heç bir futbolçu tapılmadı.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Forma No",-10} {"Ad Soyad",-25} {"Komanda",-20} {"Qol",-5}");
            Console.WriteLine(new string('-', 70));
            foreach (var p in players)
                Console.WriteLine($"{p.Id,-5} {p.JerseyNumber,-10} {p.FullName,-25} {p.Team?.Name ?? "-",-20} {p.GoalsScored,-5}");
        }

        private void GetAllPlayers()
        {
            Console.Clear();
            Console.WriteLine("=== BÜTÜN FUTBOLÇULAR ===\n");
            PrintPlayers(_playerService.GetAllPlayers());
            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

        private void GetPlayersByTeam()
        {
            Console.Clear();
            Console.WriteLine("=== KOMANDA ÜZRƏ FUTBOLÇULAR ===\n");

            var teams = _teamService.GetAllTeams();
            if (!teams.Any())
            {
                Console.WriteLine("Heç bir komanda tapılmadı."); Console.ReadLine(); return;
            }

            Console.WriteLine("Komandalar:");
            foreach (var t in teams)
                Console.WriteLine($"  {t.Id}. {t.Name}");

            Console.Write("\nKomanda ID: ");
            if (!int.TryParse(Console.ReadLine(), out int teamId))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Clear();
            var team = _teamService.GetTeamById(teamId);
            Console.WriteLine($"=== {team?.Name ?? "Komanda"} FUTBOLÇULARI ===\n");
            PrintPlayers(_playerService.GetPlayersByTeam(teamId));
            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

        private void AddPlayer()
        {
            Console.Clear();
            Console.WriteLine("=== FUTBOLÇU ƏLAVƏ ET ===\n");

            var teams = _teamService.GetAllTeams();
            if (!teams.Any())
            {
                Console.WriteLine("Əvvəlcə komanda əlavə edin!"); Console.ReadLine(); return;
            }

            Console.WriteLine("Komandalar:");
            foreach (var t in teams)
                Console.WriteLine($"  {t.Id}. {t.Name}");

            Console.Write("\nKomanda ID: ");
            if (!int.TryParse(Console.ReadLine(), out int teamId))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Ad Soyad: ");
            var fullName = Console.ReadLine() ?? "";

            Console.Write("Forma nömrəsi: ");
            if (!int.TryParse(Console.ReadLine(), out int jerseyNumber))
            {
                Console.WriteLine("Yanlış format."); Console.ReadLine(); return;
            }

            try
            {
                _playerService.AddPlayer(new Player
                {
                    FullName = fullName,
                    JerseyNumber = jerseyNumber,
                    TeamId = teamId
                });
                Console.WriteLine("\nFutbolçu uğurla əlavə edildi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void UpdatePlayer()
        {
            Console.Clear();
            Console.WriteLine("=== FUTBOLÇU YENİLƏ ===\n");

            GetAllPlayers();

            Console.Write("Yeniləmək istədiyiniz futbolçunun ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            var player = _playerService.GetPlayerById(id);
            if (player == null)
            {
                Console.WriteLine("Futbolçu tapılmadı."); Console.ReadLine(); return;
            }

            Console.Write($"Yeni ad ({player.FullName}): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) player.FullName = name;

            Console.Write($"Yeni forma nömrəsi ({player.JerseyNumber}): ");
            var jerseyInput = Console.ReadLine();
            if (int.TryParse(jerseyInput, out int newJersey)) player.JerseyNumber = newJersey;

            try
            {
                _playerService.UpdatePlayer(player);
                Console.WriteLine("\nFutbolçu uğurla yeniləndi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void DeletePlayer()
        {
            Console.Clear();
            Console.WriteLine("=== FUTBOLÇU SİL ===\n");

            GetAllPlayers();

            Console.Write("Silmək istədiyiniz futbolçunun ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Əminsiniz? (b/x): ");
            if (Console.ReadLine()?.ToLower() != "b") return;

            try
            {
                _playerService.DeletePlayer(id);
                Console.WriteLine("\nFutbolçu uğurla silindi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}

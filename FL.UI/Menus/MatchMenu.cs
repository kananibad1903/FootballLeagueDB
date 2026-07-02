
using FL.BLL.Services.Interfaces;
using FL.DAL.Entities;
using FL.BLL.Services.Interfaces;
using FL.BLL.Services.Implementations;
namespace FL.UI.Menus
{
    public class MatchMenu
    {
        private readonly IMatchService _matchService;
        private readonly ITeamService _teamService;
        private readonly IPlayerService _playerService;

        public MatchMenu(IMatchService matchService, ITeamService teamService, IPlayerService playerService)
        {
            _matchService = matchService;
            _teamService = teamService;
            _playerService = playerService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║            OYUNLAR                ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Bütün oyunları göstər        ║");
                Console.WriteLine("║  2. Həftə üzrə göstər            ║");
                Console.WriteLine("║  3. Oyun əlavə et                ║");
                Console.WriteLine("║  4. Oyun sil                     ║");
                Console.WriteLine("║  0. Geri                         ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                switch (Console.ReadLine())
                {
                    case "1": GetAllMatches(); break;
                    case "2": GetMatchesByWeek(); break;
                    case "3": AddMatch(); break;
                    case "4": DeleteMatch(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void PrintMatches(List<Match> matches)
        {
            if (!matches.Any())
            {
                Console.WriteLine("Heç bir oyun tapılmadı.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Həftə",-7} {"Ev Sahibi",-20} {"Hesab",-8} {"Qonaq",-20}");
            Console.WriteLine(new string('-', 65));
            foreach (var m in matches)
                Console.WriteLine($"{m.Id,-5} {m.WeekNumber,-7} {m.HomeTeam?.Name ?? "-",-20} {m.HomeGoals}-{m.AwayGoals,-6} {m.AwayTeam?.Name ?? "-",-20}");
        }

        private void GetAllMatches()
        {
            Console.Clear();
            Console.WriteLine("=== BÜTÜN OYUNLAR ===\n");
            PrintMatches(_matchService.GetAllMatches());
            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

        private void GetMatchesByWeek()
        {
            Console.Clear();
            Console.Write("Həftə nömrəsi: ");
            if (!int.TryParse(Console.ReadLine(), out int week))
            {
                Console.WriteLine("Yanlış format."); Console.ReadLine(); return;
            }

            Console.Clear();
            Console.WriteLine($"=== {week}. HƏFTƏ OYUNLARI ===\n");
            PrintMatches(_matchService.GetMatchesByWeek(week));
            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

        private void AddMatch()
        {
            Console.Clear();
            Console.WriteLine("=== OYUN ƏLAVƏ ET ===\n");

            var teams = _teamService.GetAllTeams();
            if (teams.Count < 2)
            {
                Console.WriteLine("Ən azı 2 komanda olmalıdır!"); Console.ReadLine(); return;
            }

            Console.WriteLine("Komandalar:");
            foreach (var t in teams)
                Console.WriteLine($"  {t.Id}. {t.Name}");

            Console.Write("\nHəftə nömrəsi: ");
            if (!int.TryParse(Console.ReadLine(), out int week))
            {
                Console.WriteLine("Yanlış format."); Console.ReadLine(); return;
            }

            Console.Write("Ev sahibi komanda ID: ");
            if (!int.TryParse(Console.ReadLine(), out int homeId))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Qonaq komanda ID: ");
            if (!int.TryParse(Console.ReadLine(), out int awayId))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Ev sahibinin qol sayı: ");
            if (!int.TryParse(Console.ReadLine(), out int homeGoals))
            {
                Console.WriteLine("Yanlış format."); Console.ReadLine(); return;
            }

            Console.Write("Qonağın qol sayı: ");
            if (!int.TryParse(Console.ReadLine(), out int awayGoals))
            {
                Console.WriteLine("Yanlış format."); Console.ReadLine(); return;
            }

            // Qol atan futbolçular
            var goals = new List<MatchGoal>();
            int totalGoals = homeGoals + awayGoals;

            if (totalGoals > 0)
            {
                Console.WriteLine($"\nCəmi {totalGoals} qol var. Qol atan futbolçuları daxil edin.");

                var homePlayers = _playerService.GetPlayersByTeam(homeId);
                var awayPlayers = _playerService.GetPlayersByTeam(awayId);

                Console.WriteLine("\nEv sahibi futbolçular:");
                foreach (var p in homePlayers)
                    Console.WriteLine($"  ID:{p.Id} | #{p.JerseyNumber} {p.FullName}");

                Console.WriteLine("\nQonaq futbolçular:");
                foreach (var p in awayPlayers)
                    Console.WriteLine($"  ID:{p.Id} | #{p.JerseyNumber} {p.FullName}");

                Console.WriteLine("\nQol atan futbolçuları daxil edin (bitirmək üçün 0 yazın):");

                while (true)
                {
                    Console.Write("Futbolçu ID (0 - bitir): ");
                    if (!int.TryParse(Console.ReadLine(), out int playerId) || playerId == 0) break;

                    Console.Write("Qol sayı: ");
                    if (!int.TryParse(Console.ReadLine(), out int goalCount) || goalCount <= 0)
                    {
                        Console.WriteLine("Yanlış qol sayı."); continue;
                    }

                    goals.Add(new MatchGoal { PlayerId = playerId, GoalCount = goalCount });
                    Console.WriteLine("Əlavə edildi.");
                }
            }

            try
            {
                var match = new Match
                {
                    WeekNumber = week,
                    HomeTeamId = homeId,
                    AwayTeamId = awayId,
                    HomeGoals = homeGoals,
                    AwayGoals = awayGoals
                };

                _matchService.AddMatch(match, goals);
                Console.WriteLine("\nOyun uğurla əlavə edildi! Statistikalar yeniləndi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }

        private void DeleteMatch()
        {
            Console.Clear();
            Console.WriteLine("=== OYUN SİL ===\n");

            GetAllMatches();

            Console.Write("Silmək istədiyiniz oyunun ID-si: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            Console.Write("Əminsiniz? (b/x): ");
            if (Console.ReadLine()?.ToLower() != "b") return;

            try
            {
                _matchService.DeleteMatch(id);
                Console.WriteLine("\nOyun uğurla silindi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nXəta: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}

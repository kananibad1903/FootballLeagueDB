using FL.BLL.Services.Interfaces;
using FL.BLL.Services.Implementations;

namespace FL.UI.Menus
{
    public class ReportMenu
    {
        private readonly ITeamService _teamService;
        private readonly IPlayerService _playerService;
        private readonly IMatchService _matchService;

        public ReportMenu(ITeamService teamService, IPlayerService playerService, IMatchService matchService)
        {
            _teamService = teamService;
            _playerService = playerService;
            _matchService = matchService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║           HESABATLAR              ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Puan cədvəli                 ║");
                Console.WriteLine("║  2. Bir komandanın vəziyyəti     ║");
                Console.WriteLine("║  3. Ən çox qol atan komandalar   ║");
                Console.WriteLine("║  4. Ən çox qol yeyən komandalar  ║");
                Console.WriteLine("║  5. Ən çox qol atan futbolçular  ║");
                Console.WriteLine("║  0. Geri                         ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowStandings(); break;
                    case "2": ShowTeamDetails(); break;
                    case "3": ShowTopScoringTeams(); break;
                    case "4": ShowMostConcededTeams(); break;
                    case "5": ShowTopScorers(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void ShowStandings()
        {
            Console.Clear();
            Console.WriteLine("=== PUAN CƏDVƏLİ ===\n");

            var teams = _teamService.GetAllTeams()
                .OrderByDescending(t => t.Wins * 3 + t.Draws)
                .ThenByDescending(t => t.GoalScored - t.GoalConceded)
                .ThenByDescending(t => t.GoalScored)
                .ToList();

            Console.WriteLine($"{"#",-4} {"Komanda",-20} {"O",-4} {"G",-4} {"H",-4} {"M",-4} {"AQ",-5} {"YQ",-5} {"AVR",-6} {"X",-5}");
            Console.WriteLine(new string('-', 65));

            int rank = 1;
            foreach (var t in teams)
            {
                int played = t.Wins + t.Draws + t.Losses;
                int points = t.Wins * 3 + t.Draws;
                int avg = t.GoalScored - t.GoalConceded;
                Console.WriteLine($"{rank,-4} {t.Name,-20} {played,-4} {t.Wins,-4} {t.Draws,-4} {t.Losses,-4} {t.GoalScored,-5} {t.GoalConceded,-5} {avg,-6} {points,-5}");
                rank++;
            }

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

       
        private void ShowTeamDetails()
        {
            Console.Clear();
            Console.WriteLine("=== KOMANDA VƏZİYYƏTİ ===\n");

            var teams = _teamService.GetAllTeams();
            foreach (var t in teams)
                Console.WriteLine($"  {t.Id}. {t.Name}");

            Console.Write("\nKomanda ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID."); Console.ReadLine(); return;
            }

            var team = _teamService.GetTeamById(id);
            if (team == null)
            {
                Console.WriteLine("Komanda tapılmadı."); Console.ReadLine(); return;
            }

            Console.Clear();
            int played = team.Wins + team.Draws + team.Losses;
            int points = team.Wins * 3 + team.Draws;
            int avg = team.GoalScored - team.GoalConceded;

            Console.WriteLine($"=== {team.Name.ToUpper()} ===\n");
            Console.WriteLine($"{"Komanda",-20} {"O",-4} {"G",-4} {"H",-4} {"M",-4} {"AQ",-5} {"YQ",-5} {"AVR",-6} {"X",-5}");
            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"{team.Name,-20} {played,-4} {team.Wins,-4} {team.Draws,-4} {team.Losses,-4} {team.GoalScored,-5} {team.GoalConceded,-5} {avg,-6} {points,-5}");

            Console.WriteLine("\n--- Futbolçu Məlumatları ---");
            Console.WriteLine($"{"Forma No",-10} {"Ad Soyad",-25} {"Qol",-5}");
            Console.WriteLine(new string('-', 45));

            var players = _playerService.GetPlayersByTeam(id)
                .OrderByDescending(p => p.GoalsScored);

            foreach (var p in players)
                Console.WriteLine($"{p.JerseyNumber,-10} {p.FullName,-25} {p.GoalsScored,-5}");

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

 
        private void ShowTopScoringTeams()
        {
            Console.Clear();
            Console.WriteLine("=== ƏN ÇOX QOL ATAN KOMANDALAR ===\n");

            var teams = _teamService.GetAllTeams()
                .OrderByDescending(t => t.GoalScored)
                .ToList();

            Console.WriteLine($"{"#",-4} {"Komanda",-25} {"AQ",-6} {"YQ",-6}");
            Console.WriteLine(new string('-', 45));

            int rank = 1;
            foreach (var t in teams)
            {
                Console.WriteLine($"{rank,-4} {t.Name,-25} {t.GoalScored,-6} {t.GoalConceded,-6}");
                rank++;
            }

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }

       
        private void ShowMostConcededTeams()
        {
            Console.Clear();
            Console.WriteLine("=== ƏN ÇOX QOL YEYƏN KOMANDALAR ===\n");

            var teams = _teamService.GetAllTeams()
                .OrderByDescending(t => t.GoalConceded)
                .ToList();

            Console.WriteLine($"{"#",-4} {"Komanda",-25} {"AQ",-6} {"YQ",-6}");
            Console.WriteLine(new string('-', 45));

            int rank = 1;
            foreach (var t in teams)
            {
                Console.WriteLine($"{rank,-4} {t.Name,-25} {t.GoalScored,-6} {t.GoalConceded,-6}");
                rank++;
            }

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }


        private void ShowTopScorers()
        {
            Console.Clear();
            Console.WriteLine("=== LİQADA ƏN ÇOX QOL ATAN FUTBOLÇULAR ===\n");

            var players = _playerService.GetAllPlayers()
                .Where(p => p.GoalsScored > 0)
                .OrderByDescending(p => p.GoalsScored)
                .ToList();

            if (!players.Any())
            {
                Console.WriteLine("Hələ heç bir qol vurulmayıb.");
            }
            else
            {
                Console.WriteLine($"{"#",-4} {"Komanda",-20} {"Forma No",-10} {"Ad Soyad",-25} {"Qol",-5}");
                Console.WriteLine(new string('-', 68));

                int rank = 1;
                foreach (var p in players)
                {
                    Console.WriteLine($"{rank,-4} {p.Team?.Name ?? "-",-20} {p.JerseyNumber,-10} {p.FullName,-25} {p.GoalsScored,-5}");
                    rank++;
                }
            }

            Console.WriteLine("\nDavam etmək üçün Enter basın.");
            Console.ReadLine();
        }
    }
}

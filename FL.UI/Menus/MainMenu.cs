
using FL.BLL.Services.Interfaces;
using FL.BLL.Services.Interfaces;
using FL.BLL.Services.Implementations;

namespace FL.UI.Menus
{
    public class MainMenu
    {
        private readonly ITeamService _teamService;
        private readonly IStadiumService _stadiumService;
        private readonly IPlayerService _playerService;
        private readonly IMatchService _matchService;

        public MainMenu(
            ITeamService teamService,
            IStadiumService stadiumService,
            IPlayerService playerService,
            IMatchService matchService)
        {
            _teamService = teamService;
            _stadiumService = stadiumService;
            _playerService = playerService;
            _matchService = matchService;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║     FUTBOL LİQASI SİSTEMİ        ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Komandalar                   ║");
                Console.WriteLine("║  2. Stadionlar                   ║");
                Console.WriteLine("║  3. Futbolçular                  ║");
                Console.WriteLine("║  4. Oyunlar                      ║");
                Console.WriteLine("║  5. Hesabatlar                   ║");
                Console.WriteLine("║  0. Çıxış                        ║");
                Console.WriteLine("╚══════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        new TeamMenu(_teamService, _stadiumService).Show();
                        break;
                    case "2":
                        new StadiumMenu(_stadiumService).Show();
                        break;
                    case "3":
                        new PlayerMenu(_playerService, _teamService).Show();
                        break;
                    case "4":
                        new MatchMenu(_matchService, _teamService, _playerService).Show();
                        break;
                    case "5":
                        new ReportMenu(_teamService, _playerService, _matchService).Show();
                        break;
                    case "0":
                        Console.WriteLine("Proqramdan çıxılır...");
                        return;
                    default:
                        Console.WriteLine("Yanlış seçim. Davam etmək üçün Enter basın.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}


using FL.BLL.Services.Implementations;
using FL.BLL.Services.Interfaces;
using FL.DAL.Data;
using FL.DAL.Repositories.Implementations;
using FL.DAL.Repositories.Interfaces;
using FL.UI.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FL.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString);
            var context = new AppDbContext(optionsBuilder.Options);

            
            ITeamRepository teamRepository = new TeamRepository(context);
            IStadiumRepository stadiumRepository = new StadiumRepository(context);
            IPlayerRepository playerRepository = new PlayerRepository(context);
            IMatchRepository matchRepository = new MatchRepository(context);

            
            ITeamService teamService = new TeamService(teamRepository);
            IStadiumService stadiumService = new StadiumService(stadiumRepository);
            IPlayerService playerService = new PlayerService(playerRepository);
            IMatchService matchService = new MatchService(matchRepository, teamRepository, playerRepository);

           
            var mainMenu = new MainMenu(teamService, stadiumService, playerService, matchService);
            mainMenu.Show();
        }
    }
}

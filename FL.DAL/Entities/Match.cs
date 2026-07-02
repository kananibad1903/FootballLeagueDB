using FL.DAL.Entities.FL.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FL.DAL.Entities
{
    public class Match
    {
        public int Id { get; set; }
        public int WeekNumber { get; set; }

        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;

        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;

        public int HomeGoals { get; set; }
        public int AwayGoals { get; set; }

        public ICollection<MatchGoal> Goals { get; set; } = new List<MatchGoal>();
    }
}



using System;
using System.Collections.Generic;
using System.Text;

namespace FL.DAL.Entities
{
    public class MatchGoal
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public int PlayerId { get; set; }
        public Player Player { get; set; } = null!;

        public int GoalCount { get; set; }
    }
}

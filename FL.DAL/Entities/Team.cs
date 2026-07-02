using System;
using System.Collections.Generic;
using System.Text;

namespace FL.DAL.Entities
{
    namespace FL.DAL.Entities
    {
        public class Team
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int Code { get; set; }

            public int Wins { get; set; } = 0;
            public int Draws { get; set; } = 0;
            public int Losses { get; set; } = 0;
            public int GoalScored { get; set; } = 0;
            public int GoalConceded { get; set; } = 0;

            public int StadiumId { get; set; }
            public Stadium Stadium { get; set; } = null!;

            public ICollection<Player> Players { get; set; } = new List<Player>();
        }
    }
}

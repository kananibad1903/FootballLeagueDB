using FL.DAL.Entities.FL.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FL.DAL.Entities
{
    public class Player
    {
        public int Id { get; set; }
        public int JerseyNumber { get; set; }   
        public string FullName { get; set; } = string.Empty;
        public int GoalsScored { get; set; } = 0;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;
    }
}

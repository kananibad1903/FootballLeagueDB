using FL.DAL.Entities.FL.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FL.DAL.Entities
{
    public class Stadium
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; } = 0;
        public ICollection<Team> Teams { get; set; }=new List<Team>();

    }
}

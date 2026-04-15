using System;
using System.Collections.Generic;
using System.Text;

namespace AI_Ticketing_System.Core.Entities
{
    public enum Expertise
    {
        Software,
        Hardware,
        Network,
        Subscription,
        Performance
    }

    public class Engineer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public Expertise Role { get; set; }
        public bool IsAvailable { get; set; } = true;

        // Navigation
        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AI_Ticketing_System.Core.DTOs
{
    public class EngineerTicketDto
    {
        public int TicketId { get; set; }
        public string Description { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Priority { get; set; } = null!;
    }
}
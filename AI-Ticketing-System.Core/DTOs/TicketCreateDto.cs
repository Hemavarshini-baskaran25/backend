
using System.ComponentModel.DataAnnotations;

namespace AI_Ticketing_System.Core.DTOs
{
    namespace AI_Ticketing_System.Core.DTOs
    {
        public class TicketCreateDto
        {
            public string Description { get; set; } = null!;
            public string? Category { get; set; } // Optional, AI can predict
        }
    }
}
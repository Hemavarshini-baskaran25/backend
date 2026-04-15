using System;
using System.Collections.Generic;
using System.Text;

namespace AI_Ticketing_System.Core.DTOs
{
    public class EngineerResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Role { get; set; } = null!;
        public bool IsAvailable { get; set; }
    }
}
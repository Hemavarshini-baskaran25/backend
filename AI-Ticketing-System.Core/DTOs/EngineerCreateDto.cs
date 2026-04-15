using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using AI_Ticketing_System.Core.Entities;

namespace AI_Ticketing_System.Core.DTOs
{
    public class EngineerCreateDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public Expertise Role { get; set; }
    }
}
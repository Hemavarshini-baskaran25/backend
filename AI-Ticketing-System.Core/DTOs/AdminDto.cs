using System;
using System.Collections.Generic;
using System.Text;

namespace AI_Ticketing_System.Core.DTOs
{
    public class AdminRegisterDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class AdminLoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}

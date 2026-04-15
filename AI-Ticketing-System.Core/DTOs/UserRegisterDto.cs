using AI_Ticketing_System.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AI_Ticketing_System.Core.DTOs
{
    public class UserRegisterDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; } = UserRole.User;
    }
}

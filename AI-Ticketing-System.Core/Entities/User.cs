using System;
using System.Collections.Generic;

namespace AI_Ticketing_System.Core.Entities
{
    public enum UserRole
    {
        User,
        Engineer,
        Admin
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;

        // Add this property
        public string Password { get; set; } = null!;

        public UserRole Role { get; set; } = UserRole.User;

        // Navigation
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
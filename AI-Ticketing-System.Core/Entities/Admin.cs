using System;
using System.Collections.Generic;

namespace AI_Ticketing_System.Core.Entities
{
    public class Admin
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!; // hash in production

        // Optional: Track created/modified date
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
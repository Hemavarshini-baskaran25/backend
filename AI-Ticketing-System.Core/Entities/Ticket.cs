using System;
using System.Collections.Generic;
using System.Text;


namespace AI_Ticketing_System.Core.Entities
{
    public enum TicketStatus
    {
        Open,
        InProgress,
        Resolved,
        Expired
    }

    public class Ticket
    {
        public int Id { get; set; }

        public string Description { get; set; }
        public string Category { get; set; }
        public string Priority { get; set; }

        public TicketStatus Status { get; set; }

        public int UserId { get; set; }   // FK
        public User User { get; set; }    // Navigation

        public int AssignedEmployeeId { get; set; }
        public Engineer AssignedEmployee { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public bool IsExpired { get; set; }
    }
}
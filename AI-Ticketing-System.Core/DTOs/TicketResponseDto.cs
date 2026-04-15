using System;

namespace AI_Ticketing_System.Core.DTOs
{
    public class TicketResponseDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Priority { get; set; } = null!;
        public string Status { get; set; } = "Open";
        public string? AssignedEngineerName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsExpired { get; set; }
    }
}
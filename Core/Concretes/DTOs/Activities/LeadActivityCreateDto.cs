using Core.Concretes.Enums;

namespace Core.Concretes.DTOs.Activities
{
    public class LeadActivityCreateDto
    {
        public string Subject { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public ActivityType Type { get; set; }
        public string RelatedLeadId { get; set; } = null!;
        public string AssignedUserId { get; set; } = null!;
    }
}

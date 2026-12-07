using Core.Concretes.Enums;

namespace Core.Concretes.DTOs.Leads
{
    public class LeadListItemDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateTime? ConvertedAt { get; set; }
        public string? ConvertedCustomerId { get; set; }
        public string? AssignedUserId { get; set; }
        public string? AssignedUserName { get; set; }
        public LeadSource Source { get; set; }
        public LeadStatus Status { get; set; }
    }
}

using Core.Abstracts.Base;
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Concretes.Entities
{
    public class Lead : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Notes { get; set; }

        public DateTime? ConvertedAt { get; set; }
        public virtual Customer? ConvertedCustomer { get; set; }

        public LeadSource Source { get; set; }
        public LeadStatus Status { get; set; } = LeadStatus.New;

        [ForeignKey(nameof(AssignedUser))]
        public string? AssignedUserId { get; set; }
        public virtual AppUser? AssignedUser { get; set; }

        public ICollection<Activity> Activities { get; set; } = [];
    }
}

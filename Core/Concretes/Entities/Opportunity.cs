using Core.Abstracts.Base;
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Concretes.Entities
{
    public class Opportunity : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Value { get; set; }
        public string Currency { get; set; } = null!;
        public decimal ExchangeRate { get; set; } = 1.0m;
        public DateTime? ExpectedCloseDate { get; set; }
        public DateTime? ActualCloseDate { get; set; }

        [ForeignKey(nameof(AssignedUser))]
        public string? AssignedUserId { get; set; }
        public virtual AppUser? AssignedUser { get; set; }

        [ForeignKey(nameof(Customer))]
        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;

        public OpportunityStage Stage { get; set; } = OpportunityStage.Qualification;
        public OpportunityStatus Status { get; set; }

        public ICollection<Activity> Activities { get; set; } = [];
    }
}

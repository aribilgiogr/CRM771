using Core.Abstracts.Base;
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Concretes.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? TaxNumber { get; set; }
        public string? TaxOffice { get; set; }
        public string? NationalID { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsPerson { get; set; }
        public CustomerStatus Status { get; set; }

        [ForeignKey(nameof(AssignedUser))]
        public string? AssignedUserId { get; set; }
        public virtual AppUser? AssignedUser { get; set; }

        [ForeignKey(nameof(Lead))]
        public string LeadId { get; set; } = null!;
        public virtual Lead Lead { get; set; } = null!;

        public virtual ICollection<Contact> Contacts { get; set; } = [];
        public virtual ICollection<Opportunity> Opportunities { get; set; } = [];
        public ICollection<Activity> Activities { get; set; } = [];
    }
}

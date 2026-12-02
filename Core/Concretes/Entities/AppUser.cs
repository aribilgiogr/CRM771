using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.Entities
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<Activity> Activities { get; set; } = [];
        public ICollection<Lead> Leads { get; set; } = [];
        public ICollection<Customer> Customers { get; set; } = [];
        public ICollection<Opportunity> Opportunities { get; set; } = [];
    }
}

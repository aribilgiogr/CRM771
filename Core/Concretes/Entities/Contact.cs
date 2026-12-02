using Core.Abstracts.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Concretes.Entities
{
    public class Contact : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public bool IsPrimary { get; set; }

        [ForeignKey(nameof(Customer))]
        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;
    }
}

using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Contexts
{
    public class AppDbContext : IdentityDbContext<AppUser, AppUserRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public virtual DbSet<Activity> Activities { get; set; }
        public virtual DbSet<Lead> Leads { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Opportunity> Opportunities { get; set; }
        public virtual DbSet<Contact> Contacts { get; set; }


        // Fluent API Yapılandırması:
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Lead>()
                   .HasOne(l => l.ConvertedCustomer)
                   .WithOne(c => c.Lead)
                   .HasForeignKey<Customer>(c => c.LeadId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

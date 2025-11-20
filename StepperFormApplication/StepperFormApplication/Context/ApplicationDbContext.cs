using Microsoft.EntityFrameworkCore;
using StepperFormApplication.Entities;
using System;

namespace StepperFormApplication.Context
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ApplicationDraft> Drafts { get; set; }
        public DbSet<FinalSubmission> Submissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // we willl use fluent api in onder to make sure that regestred email is unique
            modelBuilder.Entity<ApplicationDraft>()
                .HasIndex(d => d.Email)
                .IsUnique(true);

            modelBuilder.Entity<ApplicationDraft>()
                .Property(d => d.DocumentPath)
                .HasMaxLength(1000);
        }
    }
}

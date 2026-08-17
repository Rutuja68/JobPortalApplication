using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using JobPortalAPI.Models;

namespace JobPortalAPI.Data
{
    public class JobPortalDbContext: DbContext
    {
        // Constructor → connection string name
        public JobPortalDbContext() : base("DefaultConnection")
        {
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // ✅ Enum string mhanum store karo DB madhe
            modelBuilder.Properties<DateTime>()
                .Configure(c => c.HasColumnType("datetime2"));

            // ❌ HasConversion REMOVE kela — EF 6 madhe nahi

            base.OnModelCreating(modelBuilder);
        }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Application> Applications { get; set; }

        public DbSet<SavedJob> SavedJobs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // ✅ New — Profile tables
        public DbSet<UserEducation> UserEducations { get; set; }
        public DbSet<UserExperience> UserExperiences { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }
        public DbSet<RecruiterProfile> RecruiterProfiles { get; set; }
    }
}
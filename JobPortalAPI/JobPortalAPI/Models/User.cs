using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobPortalAPI.Enums;
using JobPortalAPI.Models;

namespace JobPortalAPI.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        [Required, MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";

        [Required]
        public string Role { get; set; } ="User";

        [RegularExpression(@"^[0-9]{10}$")]
        public string Phone { get; set; }

        public string ProfilePhoto { get; set; }

        // ✅ New profile fields
        public string Location { get; set; }
        public string About { get; set; }
        public string Skills { get; set; }
        public string ResumeFile { get; set; }
        public string LinkedInUrl { get; set; }
        public string GitHubUrl { get; set; }

        public bool IsActive { get; set; } = true;

        
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        public ICollection<Job> PostedJobs { get; set; }
        public ICollection<Application> Applications { get; set; }
        public ICollection<UserEducation> Education { get; set; }
        public ICollection<UserExperience> Experience { get; set; }
        public ICollection<UserProject> Projects { get; set; }
    }
}
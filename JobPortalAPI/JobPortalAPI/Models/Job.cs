using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortalAPI.Models
{
    [Table("Jobs")]
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        public string Location { get; set; } = "";

       
        public decimal? Salary { get; set; }          // ✅ Fix 1: decimal? kela

        public string Category { get; set; }
        public string JobType { get; set; } = "Full-Time";
        public string Experience { get; set; }
        public string Skills { get; set; }

        public DateTime? Deadline { get; set; }        // ✅ Fix 2: Deadline add kela

        public bool IsActive { get; set; } = true;
        public DateTime? CreatedDate { get; set; } 
        //public DateTime? UpdatedDate { get; set; }

        public int PostedBy { get; set; }

        [ForeignKey("PostedBy")]
        public virtual User PostedByUser { get; set; } // ✅ Fix 3: virtual add kela

        public virtual ICollection<Application> Applications { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobPortalAPI.Models;

namespace JobPortalAPI.Models
{
   
    [Table("SavedJobs")]
    public class SavedJob
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int SavedJobId { get; set; }
        [ForeignKey("User")] public int UserId { get; set; }
        [ForeignKey("Job")] public int JobId { get; set; }
        public DateTime? SavedDate { get; set; } = DateTime.Now;
        // Navigation Properties
        public User User { get; set; }
        public Job Job { get; set; }
    }
}
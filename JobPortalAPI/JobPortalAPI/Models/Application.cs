using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobPortalAPI.Enums;

namespace JobPortalAPI.Models
{
    [Table("Applications")]
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        [StringLength(500)]
        public string ResumePath { get; set; }

        public string CoverLetter { get; set; }

        public string Status { get; set; } = "Applied";

        public DateTime? AppliedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }   

        
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }
     
    }
}
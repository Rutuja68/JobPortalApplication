using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


// ============================================================
//  Models/RecruiterProfile.cs  — New file
// ============================================================


namespace JobPortalAPI.Models
{
    [Table("RecruiterProfile")]
    public class RecruiterProfile
    {
        [Key]
        public int RecruiterProfileId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(200)]
        public string CompanyName { get; set; } = "";

        [MaxLength(1000)]
        public string CompanyDescription { get; set; }

        [MaxLength(300)]
        public string CompanyLogo { get; set; }

        [MaxLength(300)]
        public string Website { get; set; }

        [MaxLength(100)]
        public string Industry { get; set; }

        [MaxLength(150)]
        public string Location { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
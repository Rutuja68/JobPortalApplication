using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortalAPI.Models
{
    [Table("UserEducation")]
    public class UserEducation
    {
        [Key]
        public int EducationId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(150)]
        public string Degree { get; set; }

        [Required, MaxLength(200)]
        public string College { get; set; }

        public int StartYear { get; set; }
        public int? EndYear { get; set; }
        public bool IsCurrently { get; set; } = false;

        [MaxLength(50)]
        public string Grade { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

    }
}
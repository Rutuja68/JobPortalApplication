using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortalAPI.Models
{
    [Table("UserExperience")]
    public class UserExperience
    {
        [Key]
        public int ExperienceId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(200)]
        public string Company { get; set; }

        [Required, MaxLength(150)]
        public string Role { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrently { get; set; } = false;

        [MaxLength(500)]
        public string Description { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
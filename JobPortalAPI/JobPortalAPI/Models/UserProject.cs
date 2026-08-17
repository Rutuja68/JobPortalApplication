using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortalAPI.Models
{
    [Table("UserProject")]
    public class UserProject
    {
        [Key]
        public int ProjectId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(300)]
        public string TechStack { get; set; }

        [MaxLength(300)]
        public string ProjectUrl { get; set; }

        [MaxLength(300)]
        public string GitHubUrl { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
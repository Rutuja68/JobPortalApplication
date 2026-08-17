using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobPortalAPI.Models;

namespace JobPortalAPI.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int NotifId { get; set; }
        [ForeignKey("User")] public int UserId { get; set; }
        [Required][MaxLength(500)] public string Message { get; set; }
        public bool IsRead { get; set; } = false; [MaxLength(50)] public string Type { get; set; } = "General"; // Application, Status Update, General
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        // Navigation Property
        public User User { get; set; }
    }
}
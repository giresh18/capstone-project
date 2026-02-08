using System;
using System.ComponentModel.DataAnnotations;

namespace PolicyManagementApp.Entities
{
    public class PolicyEnrollment
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int PolicyId { get; set; }

        [Required]
        public string Status { get; set; } // Pending, Approved, Rejected

        public DateTime RequestedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
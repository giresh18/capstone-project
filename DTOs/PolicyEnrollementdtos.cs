using System;

namespace PolicyManagementApp.DTOs
{
    public class PolicyEnrollmentRequestDto
    {
        public int PolicyId { get; set; }
    }

    public class PolicyEnrollmentResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PolicyId { get; set; }
        public string Status { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
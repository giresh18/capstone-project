using System.ComponentModel.DataAnnotations;

namespace PolicyManagementApp.DTOs
{
    public class PolicyCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Premium must be greater than 0.")]
        public decimal PremiumAmount { get; set; }

        public bool IsActive { get; set; }
    }

    public class PolicyUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Premium must be greater than 0.")]
        public decimal PremiumAmount { get; set; }

        public bool IsActive { get; set; }
    }

    public class PolicyResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal PremiumAmount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }


}
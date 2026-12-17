using System.ComponentModel.DataAnnotations;

namespace ClinicalTrialTrackingPortal.Models
{
    public class Patient
    {
        [Required]
        public string PatientId { get; set; } = string.Empty;
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        [Required]
        public string Trial { get; set; } = string.Empty;
        [Required]
        public string? Status { get; set; } = "Screening";

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

using System.ComponentModel.DataAnnotations;

namespace s31021_kolokwium.DTOs
{
    public class CreatePatientRequest
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "Phone must be exactly 9 characters long.")]
        public string Phone { get; set; } = string.Empty;
        public CreateAppointmentRequest Appointment { get; set; }
    }
}
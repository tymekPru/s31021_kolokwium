using System.ComponentModel.DataAnnotations;

namespace s31021_kolokwium.DTOs
{
    public class CreateAppointmentRequest
    {
        [Required]
        public int DoctorId { get; set; }
        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}
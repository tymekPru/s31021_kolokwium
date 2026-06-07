using System.ComponentModel.DataAnnotations;

namespace s31021_kolokwium.Entities
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }

        public List<AppointmentService> AppointmentServices { get; set; } = [];

    }
}

using System.ComponentModel.DataAnnotations;

namespace s31021_kolokwium.Entities
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;
        [MaxLength(9)]
        public string Phone { get; set; } = string.Empty;

        List<Appointment> Appointments { get; set; } = [];
    }
}

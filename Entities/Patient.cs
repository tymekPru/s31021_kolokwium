using System.ComponentModel.DataAnnotations;

namespace s31021_kolokwium.Entities
{
    public class Patient
    {
        public int PatientId { get; set; }
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        [MaxLength(9)]
        public string Phone{ get; set; } = string.Empty;

        public List<Appointment> Appointments { get; set; } = [];
    }
}

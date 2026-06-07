using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace s31021_kolokwium.Entities
{
    [Table("Appointment_Services")]
    [PrimaryKey(nameof(AppointmentId), nameof(MedicalServiceId))]
    public class AppointmentService
    {
        public int AppointmentId { get; set; }
        [Column("ServiceId")]
        public int MedicalServiceId { get; set; }
        public int Quantity { get; set; }
        public DateTime PerformedAt { get; set; }

        public Appointment Appointment { get; set; }
        public MedicalService MedicalService { get; set; }
    }
}

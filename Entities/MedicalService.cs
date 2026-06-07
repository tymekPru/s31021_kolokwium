using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace s31021_kolokwium.Entities
{
    [Table("MedicalServices")]
    public class MedicalService
    {
        [Column("ServiceId")]
        public int MedicalServiceId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }

        public List<AppointmentService> AppointmentServices { get; set; } = [];
    }
}

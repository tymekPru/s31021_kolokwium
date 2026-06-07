using s31021_kolokwium.Entities;

namespace s31021_kolokwium.DTOs
{
    public class AppointmentResponse
    {
        public int AppointmentId { get; set; }
        public DoctorResponse Doctor { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<AppointmentServiceResponse> AppointmentServices { get; set; } = [];
    }
}

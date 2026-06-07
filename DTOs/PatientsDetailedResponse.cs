namespace s31021_kolokwium.DTOs
{
    public class PatientsDetailedResponse
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;

        public List<AppointmentResponse> Appointments { get; set; } = [];
    }
}

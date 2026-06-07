namespace s31021_kolokwium.DTOs
{
    public class AppointmentServiceResponse
    {
        public int Quantity { get; set; }
        public DateTime PerformedAt { get; set; }
        public MedicalServiceResponse MedicalService { get; set; }
    }
}
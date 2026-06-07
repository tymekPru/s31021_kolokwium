using s31021_kolokwium.DTOs;
using s31021_kolokwium.Entities;

namespace s31021_kolokwium.Data.Repositories
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetPatientsDetailedAsync();
        Task<Patient?> GetPatientByIdAsync(int id);
        Task AddPatientIfNotExistsAsync(Patient patient);
        Task AddAppointmentForPatientAsync(Patient patient, CreatePatientRequest data);
        Task<bool> CheckIfDoctorExists(int doctorId);
    }
}

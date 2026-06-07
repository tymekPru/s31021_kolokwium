using s31021_kolokwium.Controllers;
using s31021_kolokwium.DTOs;

namespace s31021_kolokwium.Services
{
    public interface IPatientService
    {
        Task<PatientCreatedResponse> CreatePatientAndAppointment(CreatePatientRequest data);
        Task<List<PatientsDetailedResponse>> GetPatientsDetailedAsync(string? lastNameFilter);
    }
}

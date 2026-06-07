using s31021_kolokwium.Controllers;
using s31021_kolokwium.Data.Repositories;
using s31021_kolokwium.DTOs;
using s31021_kolokwium.Entities;

namespace s31021_kolokwium.Services
{
    public class PatientService(
            IPatientRepository patientRepository
        ) : IPatientService
    {
        public async Task<PatientCreatedResponse> CreatePatientAndAppointment(CreatePatientRequest data)
        {
            if(patientRepository.CheckIfDoctorExists(data.Appointment.DoctorId).Result == false)
                throw new Exception($"Doctor with id {data.Appointment.DoctorId} does not exist.");

            var patient = new Patient
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                DateOfBirth = data.DateOfBirth,
                Phone = data.Phone
            };

            await patientRepository.AddPatientIfNotExistsAsync(patient);

            await patientRepository.AddAppointmentForPatientAsync(patient, data);

            return new PatientCreatedResponse
            {
                PatientId = patient.PatientId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth,
                Phone = patient.Phone
            };
        }

        public async Task<List<PatientsDetailedResponse>> GetPatientsDetailedAsync(string? lastNameFilter)
        {
            var patients = await patientRepository.GetPatientsDetailedAsync();
            
            if(!string.IsNullOrEmpty(lastNameFilter))
                patients = [.. patients.Where(x => x.LastName.Contains(lastNameFilter ?? string.Empty))];

            return patients.Select(x => new PatientsDetailedResponse
            {
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Phone = x.Phone,
                Appointments = x.Appointments.Select(a => new AppointmentResponse
                {
                    AppointmentId = a.AppointmentId,
                    Doctor = new DoctorResponse
                    {
                        FirstName = a.Doctor.FirstName,
                        LastName = a.Doctor.LastName,
                        Specialization = a.Doctor.Specialization,
                        Phone = a.Doctor.Phone
                    },
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status,
                    AppointmentServices = a.AppointmentServices.Select(s => new AppointmentServiceResponse
                    {
                        Quantity = s.Quantity,
                        PerformedAt = s.PerformedAt,
                        MedicalService = new MedicalServiceResponse
                        {
                            ServiceId = s.MedicalService.MedicalServiceId,
                            Name = s.MedicalService.Name,
                            Description = s.MedicalService.Description,
                            Price = s.MedicalService.Price,
                            DurationMinutes = s.MedicalService.DurationMinutes
                        }
                    }).ToList()
                }).ToList()
            }).ToList();
        }
    }
}

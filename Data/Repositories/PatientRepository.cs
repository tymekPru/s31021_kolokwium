using Microsoft.EntityFrameworkCore;
using s31021_kolokwium.DTOs;
using s31021_kolokwium.Entities;

namespace s31021_kolokwium.Data.Repositories
{
    public class PatientRepository(
            AppDbContext dbContext
        ): IPatientRepository
    {
        public Task AddAppointmentForPatientAsync(Patient patient, CreatePatientRequest data)
        {
            patient.Appointments.Add(new Appointment
            {
                DoctorId = data.Appointment.DoctorId,
                AppointmentDate = data.Appointment.AppointmentDate,
                Status = "Created"
            });
            return dbContext.SaveChangesAsync();
        }

        public Task AddPatientIfNotExistsAsync(Patient patient)
        {
            if(!dbContext.Patients.Any(x => x.FirstName == patient.FirstName && x.LastName == patient.LastName && x.DateOfBirth == patient.DateOfBirth))
            {
                dbContext.Patients.Add(patient);
                return dbContext.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

        public Task<bool> CheckIfDoctorExists(int doctorId)
        {
            return dbContext.Doctors.AnyAsync(x => x.DoctorId == doctorId);
        }

        public Task<Patient?> GetPatientByIdAsync(int id)
        {
            return dbContext.Patients.FirstOrDefaultAsync(x=>x.PatientId == id);
        }

        public Task<List<Patient>> GetPatientsDetailedAsync()
        {
            return dbContext.Patients
                .AsNoTracking()
                .Include(x=>x.Appointments)
                    .ThenInclude(x=>x.Doctor)
                .Include(x => x.Appointments)
                    .ThenInclude(x => x.AppointmentServices)
                        .ThenInclude(x => x.MedicalService)
                .ToListAsync();
        }
    }
}

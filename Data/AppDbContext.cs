using Microsoft.EntityFrameworkCore;
using s31021_kolokwium.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace s31021_kolokwium.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed kategorii — dane referencyjne
            modelBuilder.Entity<Patient>().HasData(
                new Patient { PatientId = 1, FirstName = "Jan", LastName = "Kowalski", DateOfBirth = DateTime.Today.AddYears(-40), Phone = "123456789" },
                new Patient { PatientId = 2, FirstName = "Anna", LastName = "Nowak", DateOfBirth = DateTime.Today.AddYears(-30), Phone = "987654321" },
                new Patient { PatientId = 3, FirstName = "Piotr", LastName = "Zieliński", DateOfBirth = DateTime.Today.AddYears(-25), Phone = "555555555" }
            );

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { DoctorId = 1, FirstName = "Adam", LastName = "Smith", Specialization = "Cardiology", Phone = "111222333" },
                new Doctor { DoctorId = 2, FirstName = "Ewa", LastName = "Johnson", Specialization = "Dermatology", Phone = "444555666" },
                new Doctor { DoctorId = 3, FirstName = "Marek", LastName = "Kowalczyk", Specialization = "Pediatrics", Phone = "777888999" }
            );

            // Seed książek z relacją do kategorii
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment { AppointmentId = 1, PatientId = 1, DoctorId = 1, AppointmentDate = DateTime.Today.AddDays(1), Status = "Scheduled" },
                new Appointment { AppointmentId = 2, PatientId = 2, DoctorId = 2, AppointmentDate = DateTime.Today.AddDays(2), Status = "Scheduled" },
                new Appointment { AppointmentId = 3, PatientId = 3, DoctorId = 3, AppointmentDate = DateTime.Today.AddDays(3), Status = "Scheduled" },
                new Appointment { AppointmentId = 4, PatientId = 1, DoctorId = 2, AppointmentDate = DateTime.Today.AddDays(4), Status = "Scheduled" },
                new Appointment { AppointmentId = 5, PatientId = 2, DoctorId = 3, AppointmentDate = DateTime.Today.AddDays(5), Status = "Scheduled" }
            );

            modelBuilder.Entity<AppointmentService>().HasData(
                new AppointmentService { AppointmentId = 1, MedicalServiceId = 1, Quantity = 1, PerformedAt = DateTime.Today.AddDays(1) },
                new AppointmentService { AppointmentId = 2, MedicalServiceId = 2, Quantity = 1, PerformedAt = DateTime.Today.AddDays(2) },
                new AppointmentService { AppointmentId = 3, MedicalServiceId = 3, Quantity = 1, PerformedAt = DateTime.Today.AddDays(3) }
            );

            modelBuilder.Entity<MedicalService>().HasData(
                new MedicalService { MedicalServiceId = 1, Name = "EKG", Description = "Elektrokardiogram", Price = 200, DurationMinutes = 30 },
                new MedicalService { MedicalServiceId = 2, Name = "USG", Description = "Ultrasonografia", Price = 300, DurationMinutes = 45 },
                new MedicalService { MedicalServiceId = 3, Name = "Konsultacja", Description = "Konsultacja lekarska", Price = 150, DurationMinutes = 20 }
            );
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<AppointmentService> AppointmentServices { get; set; }
        public DbSet<MedicalService> MedicalServices { get; set; }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace s31021_kolokwium.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "FirstName", "LastName", "Phone", "Specialization" },
                values: new object[,]
                {
                    { 1, "Adam", "Smith", "111222333", "Cardiology" },
                    { 2, "Ewa", "Johnson", "444555666", "Dermatology" },
                    { 3, "Marek", "Kowalczyk", "777888999", "Pediatrics" }
                });

            migrationBuilder.InsertData(
                table: "MedicalServices",
                columns: new[] { "ServiceId", "Description", "DurationMinutes", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Elektrokardiogram", 30, "EKG", 200m },
                    { 2, "Ultrasonografia", 45, "USG", 300m },
                    { 3, "Konsultacja lekarska", 20, "Konsultacja", 150m }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "DateOfBirth", "FirstName", "LastName", "Phone" },
                values: new object[,]
                {
                    { 1, new DateTime(1986, 6, 7, 0, 0, 0, 0, DateTimeKind.Local), "Jan", "Kowalski", "123456789" },
                    { 2, new DateTime(1996, 6, 7, 0, 0, 0, 0, DateTimeKind.Local), "Anna", "Nowak", "987654321" },
                    { 3, new DateTime(2001, 6, 7, 0, 0, 0, 0, DateTimeKind.Local), "Piotr", "Zieliński", "555555555" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "AppointmentDate", "DoctorId", "PatientId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Local), 1, 1, "Scheduled" },
                    { 2, new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Local), 2, 2, "Scheduled" },
                    { 3, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Local), 3, 3, "Scheduled" },
                    { 4, new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Local), 2, 1, "Scheduled" },
                    { 5, new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Local), 3, 2, "Scheduled" }
                });

            migrationBuilder.InsertData(
                table: "Appointment_Services",
                columns: new[] { "AppointmentId", "ServiceId", "PerformedAt", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Local), 1 },
                    { 2, 2, new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Local), 1 },
                    { 3, 3, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Local), 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointment_Services",
                keyColumns: new[] { "AppointmentId", "ServiceId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "Appointment_Services",
                keyColumns: new[] { "AppointmentId", "ServiceId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Appointment_Services",
                keyColumns: new[] { "AppointmentId", "ServiceId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MedicalServices",
                keyColumn: "ServiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MedicalServices",
                keyColumn: "ServiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MedicalServices",
                keyColumn: "ServiceId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "DoctorId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 3);
        }
    }
}

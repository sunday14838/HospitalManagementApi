using FluentAssertions;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Exceptions;
using HospitalManagementApi.Interfaces;
using HospitalManagementApi.Models;
using HospitalManagementApi.Services;
using HospitalManagementApi.Test.Helpers;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementApi.Test.Services
{
    public class AppointmentServiceTests
    {
        [Fact]
        public async Task CreateAppointment_ShouldFail_WhenDoctorDoesNotExist()
        {
            var context =
                TestDbContextFactory.Create();

            var service =
                new AppointmentService(context);

            var dto =
                new CreateAppointmentDto
                {
                    DoctorId = 999,
                    PatientId = 1,
                    AppointmentDate =
                        DateTime.UtcNow.AddDays(1),

                    Reason = "Fever"
                };

            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
        service.CreateAsync(dto)
            );

            Assert.Equal("Doctor does not exist", exception.Message);
        }

        [Fact]
        public async Task CreateAppointment_ShouldFail_WhenPatientDoesNotExist()
        {
            var context =
                TestDbContextFactory.Create();

            context.Doctors.Add(
                new Doctor
                {
                    FullName = "Dr John",
                    Specialization = "Cardiology",
                    PhoneNumber = "08012345678",
                    Email = "doctor@gmail.com"
                });

            await context.SaveChangesAsync();

            var service =
                new AppointmentService(context);

            var dto =
                new CreateAppointmentDto
                {
                    DoctorId = 1,
                    PatientId = 999,
                    AppointmentDate =
                        DateTime.UtcNow.AddDays(1),

                    Reason = "Headache"
                };

            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
        service.CreateAsync(dto)
            );

            Assert.Equal("Patient does not exist", exception.Message);
        }

        [Fact]
        public async Task CreateAppointment_ShouldCreateSuccessfully()
        {
            var context =
                TestDbContextFactory.Create();

            context.Doctors.Add(
                new Doctor
                {
                    FullName = "Dr John",
                    Specialization = "Cardiology",
                    PhoneNumber = "08012345678",
                    Email = "doctor@gmail.com"
                });

            context.Users.Add(
                new User
                {
                    FullName = "John Doe",
                    Email = "john@gmail.com",
                    PasswordHash = "hash"
                });

            await context.SaveChangesAsync();

            context.Patients.Add(
                new Patient
                {
                    UserId = 1,
                    Gender = "Male",
                    BloodGroup = "O+",
                    Address = "Lagos",
                    EmergencyContact = "08011111111",
                    DateOfBirth =
                        DateTime.UtcNow.AddYears(-25)
                });

            await context.SaveChangesAsync();

            var service =
                new AppointmentService(context);

            var dto =
                new CreateAppointmentDto
                {
                    DoctorId = 1,
                    PatientId = 1,
                    AppointmentDate =
                        DateTime.UtcNow.AddDays(1),

                    Reason = "Chest Pain"
                };

            var result =
                await service.CreateAsync(dto);

            result.Should()
                .NotBeNull();
        }
    }
}

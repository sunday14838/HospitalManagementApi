using AutoMapper;
using Hangfire;
using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Exceptions;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using HospitalManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository appointmentRepository;
        private readonly IDoctorRepository doctorRepository;
        private readonly IPatientRepository patientRepository;

        public AppointmentService(IEmailService emailService, IMapper mapper, IAppointmentRepository appointmentRepository, IDoctorRepository doctorRepository, IPatientRepository patientRepository)
        {
            _emailService = emailService;
            _mapper = mapper;
            this.appointmentRepository = appointmentRepository;
            this.doctorRepository = doctorRepository;
            this.patientRepository = patientRepository;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAsync()
        {
            var appointments = await appointmentRepository.GetAllAsync();

            var appointmentDtos = appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                DoctorId = a.DoctorId,
                PatientId = a.PatientId,
                AppointmentDate = a.AppointmentDate,
                Reason = a.Reason,
                Status = a.Status,
                CreatedAt = a.CreatedAt,
                DoctorName = a.Doctor?.FullName,
                PatientName = a.Patient?.User?.FullName
            }).ToList();

            return appointmentDtos;
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id)
        {
            var appointments = await appointmentRepository.GetByIdAsync(id);

            if (appointments == null)
            {
                return null;
            }

            var appointmentDtos = new AppointmentDto
            {
                Id = appointments.Id,
                DoctorId = appointments.DoctorId,
                PatientId = appointments.PatientId,
                AppointmentDate = appointments.AppointmentDate,
                Reason = appointments.Reason,
                Status = appointments.Status,
                CreatedAt = appointments.CreatedAt,
                DoctorName = appointments.Doctor?.FullName,
                PatientName = appointments.Patient?.User?.FullName
            };

            return appointmentDtos;
        }

        public async Task<object> CreateAsync(CreateAppointmentDto dto)
        {
            var doctorExists = await doctorRepository.DoctorExistsAsync(dto.DoctorId);

            if (!doctorExists)
                throw new NotFoundException("Doctor does not exist");

            var patientExists = await patientRepository.PatientExistsAsync(dto.PatientId);

            if (!patientExists)
                throw new NotFoundException("Patient does not exist");

            var conflict = await appointmentRepository.ConflictAsync(dto.DoctorId, dto.AppointmentDate);

            if (conflict)
                throw new BadRequestException("Doctor unavailable");

            var appointment = _mapper.Map<Appointment>(dto);

            await appointmentRepository.AddAsync(appointment);

            await appointmentRepository.SaveChangesAsync();

            var patient = await patientRepository.GetByIdAsync(dto.PatientId);

            var doctor = await doctorRepository.GetByIdAsync(dto.DoctorId);

            BackgroundJob.Enqueue<IEmailService>(service =>
                service.SendEmailAsync(
                    patient.User.Email,
                    "Appointment Confirmation",
                    $"""
                    <h2>Appointment Confirmed</h2>

                    <p>Hello {patient.User.FullName},</p>

                    <p>Your appointment has been booked successfully.</p>

                    <p><strong>Doctor:</strong> {doctor.FullName}</p>

                    <p><strong>Date:</strong> {appointment.AppointmentDate:dddd, dd MMMM yyyy}</p>

                    <p><strong>Time:</strong> {appointment.AppointmentDate:hh:mm tt}</p>

                    <p>Thank you for choosing our hospital.</p>
                    """
                    ));

            string targetEmail = patient.User.Email; // Extract the string first!
            string reminderBody = "Reminder for your doctor appointment";

            BackgroundJob.Schedule<IEmailService>(
                    service => service.SendEmailAsync(
                        targetEmail,
                        "Appointment Reminder",
                        reminderBody),
                    TimeSpan.FromMinutes(2));

            return appointment;
        }

        public async Task<string> RescheduleAsync(
            int appointmentId,
            UpdateAppointmentDto dto)
        {
            var appointment = await appointmentRepository.FindByIdAsync(appointmentId);
                

            if (appointment == null)
                throw new NotFoundException("Appointment not found");

            var conflict = await appointmentRepository.RescheduleConflictAsync(appointmentId, appointment.DoctorId, dto.AppointmentDate);

            if (conflict)
                throw new BadRequestException("Doctor unavailable at this time");

            appointment.AppointmentDate = dto.AppointmentDate;

            await appointmentRepository.SaveChangesAsync();

            return "Appointment rescheduled successfully";
        }

        public async Task<string> UpdateStatusAsync(
            int appointmentId,
            string status)
        {
            var appointment = await appointmentRepository.FindByIdAsync(appointmentId);

            if (appointment == null)
                throw new NotFoundException("Appointment not found");

            appointment.Status = status;

            await appointmentRepository.SaveChangesAsync();

            return "Status updated successfully";
        }

        public async Task<string> CancelAsync(int appointmentId)
        {
            var appointment = await appointmentRepository.FindByIdAsync(appointmentId);

            if (appointment == null)
                throw new NotFoundException("Appointment not found");

            if (appointment.Status == "Completed")
                return "Completed appointment cannot be cancelled";

            appointment.Status = "Cancelled";

            await appointmentRepository.SaveChangesAsync();

            return "Appointment cancelled";
        }
    }
}


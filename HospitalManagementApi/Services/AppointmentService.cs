using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Interfaces;
using HospitalManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;

        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<object> CreateAsync(CreateAppointmentDto dto)
        {
            var doctorExists =
                await _context.Doctors.AnyAsync(x => x.Id == dto.DoctorId);

            if (!doctorExists)
                return "Doctor does not exist";

            var patientExists =
                await _context.Patients.AnyAsync(x => x.Id == dto.PatientId);

            if (!patientExists)
                return "Patient does not exist";

            var conflict =
                await _context.Appointments.AnyAsync(a =>
                    a.DoctorId == dto.DoctorId &&
                    a.AppointmentDate == dto.AppointmentDate &&
                    a.Status != "Cancelled");

            if (conflict)
                return "Doctor already has an appointment at this time";

            var appointment = new Appointment
            {
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                AppointmentDate = dto.AppointmentDate,
                Reason = dto.Reason
            };

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return appointment;
        }

        public async Task<string> RescheduleAsync(
            int appointmentId,
            UpdateAppointmentDto dto)
        {
            var appointment =
                await _context.Appointments.FindAsync(appointmentId);

            if (appointment == null)
                return "Appointment not found";

            var conflict =
                await _context.Appointments.AnyAsync(a =>
                    a.Id != appointmentId &&
                    a.DoctorId == appointment.DoctorId &&
                    a.AppointmentDate == dto.AppointmentDate &&
                    a.Status != "Cancelled");

            if (conflict)
                return "Doctor unavailable at this time";

            appointment.AppointmentDate = dto.AppointmentDate;

            await _context.SaveChangesAsync();

            return "Appointment rescheduled successfully";
        }

        public async Task<string> UpdateStatusAsync(
            int appointmentId,
            string status)
        {
            var appointment =
                await _context.Appointments.FindAsync(appointmentId);

            if (appointment == null)
                return "Appointment not found";

            appointment.Status = status;

            await _context.SaveChangesAsync();

            return "Status updated successfully";
        }

        public async Task<string> CancelAsync(int appointmentId)
        {
            var appointment =
                await _context.Appointments.FindAsync(appointmentId);

            if (appointment == null)
                return "Appointment not found";

            if (appointment.Status == "Completed")
                return "Completed appointment cannot be cancelled";

            appointment.Status = "Cancelled";

            await _context.SaveChangesAsync();

            return "Appointment cancelled";
        }
    }
}


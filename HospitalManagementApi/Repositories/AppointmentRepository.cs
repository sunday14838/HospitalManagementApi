using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
        }

        //public Task<string> CancelAsync(int appointmentId)
        //{
           
        //}

        public Task<bool> ConflictAsync(int doctorId, DateTime appointmentDate)
        {
            return _context.Appointments.AnyAsync(a =>
            a.DoctorId == doctorId &&
            a.AppointmentDate == appointmentDate &&
            a.Status != "Cancelled");
        }

        public Task<bool> RescheduleConflictAsync(int id, int doctorId, DateTime appointmentDate)
        {
            return _context.Appointments.AnyAsync(a =>
            a.Id != id &&
            a.DoctorId == doctorId &&
            a.AppointmentDate == appointmentDate &&
            a.Status != "Cancelled");
        }

        public async Task<Appointment?> FindByIdAsync(int id)
        {
            return await _context.Appointments.FindAsync(id);
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient).ThenInclude(p=> p.User)
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient).ThenInclude(p => p.User)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        //public Task<string> RescheduleAsync(int appointmentId, UpdateAppointmentDto dto)
        //{
            
        //}

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        //public Task<string> UpdateStatusAsync(int appointmentId, string status)
        //{
            
        //}
    }
}

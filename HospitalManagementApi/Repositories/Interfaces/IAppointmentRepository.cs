using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(int id);
        Task<Appointment?> FindByIdAsync(int id);
        Task AddAsync(Appointment appointment);
        //Task<string> RescheduleAsync(int appointmentId, UpdateAppointmentDto dto);
        //Task<string> UpdateStatusAsync(int appointmentId, string status);
        //Task<string> CancelAsync(int appointmentId);
        Task<bool> ConflictAsync(int doctorId, DateTime appointmentDate);
        Task<bool> RescheduleConflictAsync(int id, int doctorId, DateTime appointmentDate);
        Task SaveChangesAsync();
    }
}

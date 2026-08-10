using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAsync();

        Task<AppointmentDto?> GetByIdAsync(int id);

        Task<object> CreateAsync(CreateAppointmentDto dto);

        Task<string> RescheduleAsync(
            int appointmentId,
            UpdateAppointmentDto dto);

        Task<string> UpdateStatusAsync(
            int appointmentId,
            string status);

        Task<string> CancelAsync(int appointmentId);
    }
}

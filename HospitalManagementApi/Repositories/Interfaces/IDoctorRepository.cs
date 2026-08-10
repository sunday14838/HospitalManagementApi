using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.DTOs.Doctor;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task<bool> DoctorExistsAsync(int id);
        Task<Doctor> GetByIdAsync(int id);
        Task<Doctor?> FindByIdAsync(int id);
        Task<IEnumerable<Doctor>> GetAllAsync();
        void Add(Doctor doctor);
        void Remove(Doctor doctor);
        Task SaveChangesAsync();
    }
}

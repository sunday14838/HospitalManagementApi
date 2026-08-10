using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<bool> PatientExistsAsync(int id);
        Task<Patient> GetByIdAsync(int id);
        Task<Patient?> FindByIdAsync(int id);
        Task<IEnumerable<Patient>> GetAllAsync(int page, int pageSize);
        void Add(Patient patient);
        void Remove(Patient patient);
        Task SaveChangesAsync();
    }
}

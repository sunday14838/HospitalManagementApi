using HospitalManagementApi.DTOs.Patient;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<Patient?> GetByIdAsync(int id);

        Task<Patient> CreateAsync(CreatePatientDto dto);

        Task<string> UpdateAsync(int id, UpdatePatientDto dto);

        Task<string> DeleteAsync(int id);
    }
}

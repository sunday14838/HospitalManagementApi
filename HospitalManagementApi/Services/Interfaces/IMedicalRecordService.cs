using HospitalManagementApi.DTOs.MedicalRecord;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Services.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<IEnumerable<MedicalRecord>> GetAllAsync();

        Task<MedicalRecord?> GetByIdAsync(int id);

        Task<MedicalRecord> CreateAsync(CreateMedicalRecordDto dto);

        Task<string> UpdateAsync(int id, UpdateMedicalRecordDto dto);

        Task<string> DeleteAsync(int id);
    }
}

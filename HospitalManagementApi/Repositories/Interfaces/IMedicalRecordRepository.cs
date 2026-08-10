using HospitalManagementApi.DTOs.MedicalRecord;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Repositories.Interfaces
{
    public interface IMedicalRecordRepository
    {
        Task<MedicalRecord?> GetByIdAsync(int id);
        Task<MedicalRecord?> FindByIdAsync(int id);
        Task<IEnumerable<MedicalRecord>> GetAllAsync();
        void Add(MedicalRecord doctor);
        void Remove(MedicalRecord doctor);
        Task SaveChangesAsync();
    }
}

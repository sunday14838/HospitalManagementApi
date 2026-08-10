using HospitalManagementApi.Models;

namespace HospitalManagementApi.Repositories.Interfaces
{
    public interface IAuditLogRepository
    {
        void Add(AuditLog log);
        Task SaveChangesAsync();
    }
}

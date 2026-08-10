using HospitalManagementApi.Data;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using HospitalManagementApi.Services.Interfaces;

namespace HospitalManagementApi.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository auditLogRepository;

        public AuditService(IAuditLogRepository auditLogRepository)
        {
            this.auditLogRepository = auditLogRepository;
        }

        public async Task LogAsync(string userEmail, string action, string entity, string details)
        {
            var log = new AuditLog
            {
                UserEmail = userEmail,
                Action = action,
                EntityName = entity,
                Details = details
            };

            auditLogRepository.Add(log);

            await auditLogRepository.SaveChangesAsync();
        }
    }
}

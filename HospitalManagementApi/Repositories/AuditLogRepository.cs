using HospitalManagementApi.Data;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext context;

        public AuditLogRepository(AppDbContext context)
        {
            this.context = context;
        }

        public void Add(AuditLog log)
        {
             context.AuditLogs.Add(log);
        }

        public Task SaveChangesAsync()
        {
            return context.SaveChangesAsync();
        }
    }
}

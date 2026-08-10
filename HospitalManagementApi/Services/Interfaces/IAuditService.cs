namespace HospitalManagementApi.Services.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(
        string userEmail,
        string action,
        string entity,
        string details);
    }
}

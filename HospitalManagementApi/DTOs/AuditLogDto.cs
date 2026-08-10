namespace HospitalManagementApi.DTOs
{
    public class AuditLogDto
    {
        public string UserEmail { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;
    }
}

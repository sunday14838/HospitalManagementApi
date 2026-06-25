namespace HospitalManagementApi.DTOs.Patient
{
    public class UpdatePatientDto
    {
        public string BloodGroup { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string EmergencyContact { get; set; } = string.Empty;
    }
}

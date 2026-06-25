namespace HospitalManagementApi.DTOs.Patient
{
    public class CreatePatientDto
    {
        public int UserId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string BloodGroup { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string EmergencyContact { get; set; } = string.Empty;
    }
}

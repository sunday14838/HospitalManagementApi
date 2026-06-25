namespace HospitalManagementApi.DTOs.Doctor
{
    public class UpdateDoctorDto
    {
        public string FullName { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
    }
}

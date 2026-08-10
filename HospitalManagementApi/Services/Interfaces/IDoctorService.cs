using HospitalManagementApi.DTOs.Doctor;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<Doctor>> GetAllAsync();

        Task<Doctor?> GetByIdAsync(int id);

        Task<DoctorResponseDto> CreateAsync(CreateDoctorDto dto);

        Task<string> UpdateAsync(int id, UpdateDoctorDto dto);

        Task<string> DeleteAsync(int id);
    }
}

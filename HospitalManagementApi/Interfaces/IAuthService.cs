using HospitalManagementApi.DTOs.Auth;

namespace HospitalManagementApi.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);

        Task<string> LoginAsync(LoginDto dto);
    }
}

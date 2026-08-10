using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Auth;
using HospitalManagementApi.Helpers;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using HospitalManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository authRepository;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IAuthRepository authRepository, JwtHelper jwtHelper)
        {
            this.authRepository = authRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await authRepository.ExistingUser(dto.Email);

            if (existingUser != null)
            {
                return "User already exists";
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                //Role = dto.Role
            };

            authRepository.Add(user);
            await authRepository.SaveChangesAsync();

            return "Registration successful";
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await authRepository.ExistingUser(dto.Email);

            if (user == null)
            {
                return "Invalid email or password";
            }

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            if (!isPasswordValid)
            {
                return "Invalid email or password";
            }

            return _jwtHelper.GenerateToken(user);
        }
    }
}

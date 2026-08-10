using HospitalManagementApi.DTOs.Auth;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        void Add(User user);
        Task<User?> ExistingUser(string email);

        Task SaveChangesAsync();
    }
}

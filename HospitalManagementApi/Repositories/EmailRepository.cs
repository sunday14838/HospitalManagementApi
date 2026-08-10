using HospitalManagementApi.Data;
using HospitalManagementApi.Repositories.Interfaces;

namespace HospitalManagementApi.Repositories
{
    public class EmailRepository : IEmailRepository
    {
        private readonly AppDbContext context;

        public EmailRepository(AppDbContext context)
        {
            this.context = context;
        }
    }
}

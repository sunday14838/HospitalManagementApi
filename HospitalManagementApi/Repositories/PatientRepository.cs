using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Patient patient)
        {
            _context.Patients.Add(patient);
        }

        public async Task<Patient?> FindByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }

        public async Task<IEnumerable<Patient>> GetAllAsync(int page, int pageSize)
        {
            return await _context.Patients
                   .Include(x => x.User)
                   .Skip((page - 1) * pageSize)
                   .Take(pageSize)
                   .ToListAsync();
        }

        public async Task<Patient> GetByIdAsync(int id)
        {
            return await _context.Patients
                .Include(p => p.User)
                .FirstAsync(p => p.Id == id);
        }

        public  Task<bool> PatientExistsAsync(int id)
        {
            return  _context.Patients.AnyAsync(x => x.Id == id);
        }

        public void Remove(Patient patient)
        {
            _context.Patients.Remove(patient);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

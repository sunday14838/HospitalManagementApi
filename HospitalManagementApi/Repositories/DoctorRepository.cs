using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _context;

        public DoctorRepository(AppDbContext context)
        {
            _context = context;
        }

        public  Task<bool> DoctorExistsAsync(int id)
        {
            return  _context.Doctors.AnyAsync(x => x.Id == id);
        }

        public async Task<Doctor> GetByIdAsync(int id)
        {
            return await _context.Doctors.FirstAsync(d => d.Id == id);
        }

        public async Task<Doctor?> FindByIdAsync(int id)
        {
            return await _context.Doctors.FindAsync(id);
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await _context.Doctors.ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Add(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
        }

        public void Remove(Doctor doctor)
        {
            _context.Doctors.Remove(doctor);
        }
    }
}

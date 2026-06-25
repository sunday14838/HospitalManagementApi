using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Doctor;
using HospitalManagementApi.Interfaces;
using HospitalManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly AppDbContext _context;

        public DoctorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await _context.Doctors.ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _context.Doctors.FindAsync(id);
        }

        public async Task<Doctor> CreateAsync(CreateDoctorDto dto)
        {
            var doctor = new Doctor
            {
                FullName = dto.FullName,
                Specialization = dto.Specialization,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email
            };

            _context.Doctors.Add(doctor);

            await _context.SaveChangesAsync();

            return doctor;
        }

        public async Task<string> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return "Doctor not found";
            }

            doctor.FullName = dto.FullName;
            doctor.Specialization = dto.Specialization;
            doctor.PhoneNumber = dto.PhoneNumber;

            await _context.SaveChangesAsync();

            return "Doctor updated successfully";
        }

        public async Task<string> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return "Doctor not found";
            }

            _context.Doctors.Remove(doctor);

            await _context.SaveChangesAsync();

            return "Doctor deleted successfully";
        }
    }
}

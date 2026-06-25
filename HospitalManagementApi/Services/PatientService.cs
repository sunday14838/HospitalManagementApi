using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Patient;
using HospitalManagementApi.Interfaces;
using HospitalManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class PatientService : IPatientService
    {
        private readonly AppDbContext _context;

        public PatientService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _context.Patients
                .Include(x => x.User)
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Patient> CreateAsync(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                UserId = dto.UserId,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                BloodGroup = dto.BloodGroup,
                Address = dto.Address,
                EmergencyContact = dto.EmergencyContact
            };

            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            return patient;
        }

        public async Task<string> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return "Patient not found";
            }

            patient.BloodGroup = dto.BloodGroup;
            patient.Address = dto.Address;
            patient.EmergencyContact = dto.EmergencyContact;

            await _context.SaveChangesAsync();

            return "Patient updated successfully";
        }

        public async Task<string> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return "Patient not found";
            }

            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            return "Patient deleted successfully";
        }
    }
}

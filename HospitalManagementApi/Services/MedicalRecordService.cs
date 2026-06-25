using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.MedicalRecord;
using HospitalManagementApi.Interfaces;
using HospitalManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly AppDbContext _context;

        public MedicalRecordService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MedicalRecord>> GetAllAsync()
        {
            return await _context.MedicalRecords
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .ToListAsync();
        }

        public async Task<MedicalRecord?> GetByIdAsync(int id)
        {
            return await _context.MedicalRecords
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<MedicalRecord> CreateAsync(
            CreateMedicalRecordDto dto)
        {
            var record = new MedicalRecord
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                Diagnosis = dto.Diagnosis,
                Prescription = dto.Prescription,
                Notes = dto.Notes
            };

            _context.MedicalRecords.Add(record);

            await _context.SaveChangesAsync();

            return record;
        }

        public async Task<string> UpdateAsync(
            int id,
            UpdateMedicalRecordDto dto)
        {
            var record = await _context.MedicalRecords.FindAsync(id);

            if (record == null)
            {
                return "Medical record not found";
            }

            record.Diagnosis = dto.Diagnosis;
            record.Prescription = dto.Prescription;
            record.Notes = dto.Notes;

            await _context.SaveChangesAsync();

            return "Medical record updated";
        }

        public async Task<string> DeleteAsync(int id)
        {
            var record = await _context.MedicalRecords.FindAsync(id);

            if (record == null)
            {
                return "Medical record not found";
            }

            _context.MedicalRecords.Remove(record);

            await _context.SaveChangesAsync();

            return "Medical record deleted";
        }
    }
}

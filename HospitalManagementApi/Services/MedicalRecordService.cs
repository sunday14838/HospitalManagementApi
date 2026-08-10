using AutoMapper;
using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.MedicalRecord;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using HospitalManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IMedicalRecordRepository medicalRecordRepository;
        private readonly IMapper _mapper;

        public MedicalRecordService(IMedicalRecordRepository medicalRecordRepository, IMapper mapper)
        {
            this.medicalRecordRepository = medicalRecordRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MedicalRecord>> GetAllAsync()
        {
            return await medicalRecordRepository.GetAllAsync();
        }

        public async Task<MedicalRecord?> GetByIdAsync(int id)
        {
            return await medicalRecordRepository.GetByIdAsync(id);
        }

        public async Task<MedicalRecord> CreateAsync(
            CreateMedicalRecordDto dto)
        {
            var record = _mapper.Map<MedicalRecord>(dto);

            medicalRecordRepository.Add(record);

            await medicalRecordRepository.SaveChangesAsync();

            return record;
        }

        public async Task<string> UpdateAsync(
            int id,
            UpdateMedicalRecordDto dto)
        {
            var record = await medicalRecordRepository.FindByIdAsync(id);

            if (record == null)
            {
                return "Medical record not found";
            }

            record.Diagnosis = dto.Diagnosis;
            record.Prescription = dto.Prescription;
            record.Notes = dto.Notes;

            await medicalRecordRepository.SaveChangesAsync();

            return "Medical record updated";
        }

        public async Task<string> DeleteAsync(int id)
        {
            var record = await medicalRecordRepository.FindByIdAsync(id);

            if (record == null)
            {
                return "Medical record not found";
            }

            medicalRecordRepository.Remove(record);

            await medicalRecordRepository.SaveChangesAsync();

            return "Medical record deleted";
        }
    }
}

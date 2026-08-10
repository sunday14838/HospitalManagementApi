using AutoMapper;
using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Patient;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories.Interfaces;
using HospitalManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IPatientRepository patientRepository, IMapper mapper)
        {
            this.patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync(int page, int pageSize)
        {
            return await patientRepository.GetAllAsync(page, pageSize);
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await patientRepository.GetByIdAsync(id);
        }

        public async Task<Patient> CreateAsync(CreatePatientDto dto)
        {
            var patient = _mapper.Map<Patient>(dto);

            patientRepository.Add(patient);

            await patientRepository.SaveChangesAsync();

            return patient;
        }

        public async Task<string> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await patientRepository.FindByIdAsync(id);

            if (patient == null)
            {
                return "Patient not found";
            }

            patient.BloodGroup = dto.BloodGroup;
            patient.Address = dto.Address;
            patient.EmergencyContact = dto.EmergencyContact;

            await patientRepository.SaveChangesAsync();

            return "Patient updated successfully";
        }

        public async Task<string> DeleteAsync(int id)
        {
            var patient = await patientRepository.FindByIdAsync(id);

            if (patient == null)
            {
                return "Patient not found";
            }

           patientRepository.Remove(patient);

            await patientRepository.SaveChangesAsync();

            return "Patient deleted successfully";
        }
    }
}

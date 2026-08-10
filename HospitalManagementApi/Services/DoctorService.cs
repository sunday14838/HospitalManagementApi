using AutoMapper;
using HospitalManagementApi.Data;
using HospitalManagementApi.DTOs.Doctor;
using HospitalManagementApi.Exceptions;
using HospitalManagementApi.Models;
using HospitalManagementApi.Repositories;
using HospitalManagementApi.Repositories.Interfaces;
using HospitalManagementApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementApi.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository doctorRepository;
        private readonly ILogger<DoctorService> _logger;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService( 
            IDoctorRepository doctorRepository,
            ILogger<DoctorService> logger, 
            IAuditService auditService, IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            this.doctorRepository = doctorRepository;
            _logger = logger;
            _auditService = auditService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
           return await doctorRepository.GetAllAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            var doctor = await doctorRepository.FindByIdAsync(id);

            if (doctor == null)
            {
                _logger.LogWarning("Doctor with Id {DoctorId} was not found.", id);
            }

            return doctor;
        }

        public async Task<DoctorResponseDto> CreateAsync(CreateDoctorDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {

                var doctor = _mapper.Map<Doctor>(dto);

                // Log when creating a doctor
                _logger.LogInformation("Creating doctor {DoctorName}", doctor.FullName);

                doctorRepository.Add(doctor);
                await _unitOfWork.SaveChangesAsync();

                // Call the audit service only after a successful database save
                await _auditService.LogAsync("admin@gmail.com", "Create", "Doctor", $"Doctor {doctor.FullName} created.");

                await _unitOfWork.CommitAsync();

                var doctorDto = _mapper.Map<DoctorResponseDto>(doctor);

                return doctorDto;
            }
            catch (Exception exception)
            {
                await _unitOfWork.RollbackAsync();
                // Log unexpected errors
                _logger.LogError(exception, "An error occurred while creating a doctor.");
                throw;
            }
        }


        public async Task<string> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            try
            {
                var doctor = await doctorRepository.FindByIdAsync(id);

                if (doctor == null)
                {
                    // Log when a doctor to update is not found
                    _logger.LogWarning("Doctor with Id {DoctorId} was not found.", id);
                    throw new NotFoundException("Doctor not found");
                }

                // Log the intent to update
                _logger.LogInformation("Updating doctor {DoctorName} (Id: {DoctorId})", doctor.FullName, id);

                doctor.FullName = dto.FullName;
                doctor.Specialization = dto.Specialization;
                doctor.PhoneNumber = dto.PhoneNumber;

                await doctorRepository.SaveChangesAsync();
                return "Doctor updated successfully";
            }
            catch (NotFoundException)
            {
                // Re-throw known exceptions so they aren't caught as unexpected errors
                throw;
            }
            catch (Exception exception)
            {
                // Log unexpected database or server errors
                _logger.LogError(exception, "An error occurred while updating doctor with Id {DoctorId}.", id);
                throw;
            }
        }

        public async Task<string> DeleteAsync(int id)
        {
            try
            {
                var doctor = await doctorRepository.FindByIdAsync(id);

                if (doctor == null)
                {
                    // Log when a doctor to delete is not found
                    _logger.LogWarning("Doctor with Id {DoctorId} was not found.", id);
                    throw new NotFoundException("Doctor not found");
                }

                // Log the intent to delete
                _logger.LogInformation("Deleting doctor {DoctorName} (Id: {DoctorId})", doctor.FullName, id);

                doctorRepository.Remove(doctor);
                await doctorRepository.SaveChangesAsync();
                return "Doctor deleted successfully";
            }
            catch (NotFoundException)
            {
                throw;
            }
            catch (Exception exception)
            {
                // Log unexpected database or server errors
                _logger.LogError(exception, "An error occurred while deleting doctor with Id {DoctorId}.", id);
                throw;
            }
        }
    }
}

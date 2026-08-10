using AutoMapper;
using HospitalManagementApi.DTOs;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.DTOs.Doctor;
using HospitalManagementApi.DTOs.MedicalRecord;
using HospitalManagementApi.DTOs.Patient;
using HospitalManagementApi.Models;

namespace HospitalManagementApi.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Appointment, CreateAppointmentDto>().ReverseMap();
            CreateMap<Appointment, UpdateAppointmentDto>().ReverseMap();
            CreateMap<Appointment, UpdateAppointmentStatusDto>().ReverseMap();

            CreateMap<Doctor, CreateDoctorDto>().ReverseMap();
            CreateMap<Doctor, UpdateDoctorDto>().ReverseMap();
            CreateMap<Doctor, DoctorResponseDto>().ReverseMap();

            CreateMap<MedicalRecord, CreateMedicalRecordDto>().ReverseMap();
            CreateMap<MedicalRecord, UpdateMedicalRecordDto>().ReverseMap();

            CreateMap<Patient, CreatePatientDto>().ReverseMap();
            CreateMap<Patient, UpdatePatientDto>().ReverseMap();

            CreateMap<AuditLog, AuditLogDto>().ReverseMap();
        }
    }
}

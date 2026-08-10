using FluentValidation;
using HospitalManagementApi.DTOs.Appointment;

namespace HospitalManagementApi.Validators
{
    public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
    {
        public CreateAppointmentDtoValidator()
        {
            RuleFor(x => x.DoctorId)
                .GreaterThan(0);

            RuleFor(x => x.PatientId)
                .GreaterThan(0);

            RuleFor(x => x.Reason)
                .NotEmpty();

            RuleFor(x => x.AppointmentDate)
                .GreaterThan(DateTime.UtcNow);
        }
    }
}

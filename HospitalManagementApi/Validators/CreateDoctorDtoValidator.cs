using FluentValidation;
using HospitalManagementApi.DTOs.Doctor;

namespace HospitalManagementApi.Validators
{
    public class CreateDoctorDtoValidator : AbstractValidator<CreateDoctorDto>
    {
        public CreateDoctorDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty();

            RuleFor(x => x.Specialization)
                .NotEmpty();

            RuleFor(x => x.Email)
                .EmailAddress();

            RuleFor(x => x.PhoneNumber)
                .NotEmpty();
        }
    }
}

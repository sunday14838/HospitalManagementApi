using FluentValidation;
using HospitalManagementApi.DTOs.Auth;

namespace HospitalManagementApi.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x=>x.FullName).NotEmpty();

            RuleFor(x => x.Email).NotEmpty().EmailAddress();

            RuleFor(x => x.Password).NotEmpty().MinimumLength(4);

            //RuleFor(x => x.Role).NotEmpty();
        }
    }
}

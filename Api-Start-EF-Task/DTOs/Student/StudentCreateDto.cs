using FluentValidation;
using Microsoft.AspNetCore.Rewrite;
using System.ComponentModel.DataAnnotations;

namespace Api_Start_EF_Task.DTOs.Student
{
    public class StudentCreateDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Adress { get; set; }
        public int Age { get; set; }
    }
    public class StudentCreateDtoValidator : AbstractValidator<StudentCreateDto> 
    {
        public StudentCreateDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("FullName is required");

            RuleFor(x => x.Email)
               .NotEmpty().WithMessage("Email is required")
               .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Age)
                .InclusiveBetween(18, 99).WithMessage("Age must be between 18 and 99");
        }
    }

}

using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace Api_Start_EF_Task.DTOs.Student
{
    public class StudentEditDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public int Age { get; set; }
    }
    public class StudentEditDtoValidator : AbstractValidator<StudentEditDto>
    {
        public StudentEditDtoValidator()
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

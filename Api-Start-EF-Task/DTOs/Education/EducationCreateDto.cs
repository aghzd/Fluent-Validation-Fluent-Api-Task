using Api_Start_EF_Task.DTOs.Student;
using FluentValidation;

namespace Api_Start_EF_Task.DTOs.Education
{
    public class EducationCreateDto
    {
        public string Name { get; set; }
    }
    public class EducationCreateDtoValidator : AbstractValidator<EducationCreateDto>
    {
        public EducationCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");
        }
    }
}

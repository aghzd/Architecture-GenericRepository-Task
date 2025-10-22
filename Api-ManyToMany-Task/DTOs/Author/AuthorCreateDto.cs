using FluentValidation;

namespace Api_ManyToMany_Task.DTOs.Author
{
    public class AuthorCreateDto
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
    public class AuthorCreateDtoValidator : AbstractValidator<AuthorCreateDto>
    {
        public AuthorCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Age)
                .InclusiveBetween(1, 100).WithMessage("Age must be 1-100");
        }
    }
}
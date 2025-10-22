using Api_ManyToMany_Task.DTOs.Author;
using FluentValidation;

namespace Api_ManyToMany_Task.DTOs.Book
{
    public class BookCreateDto
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public List<int> AuthorIds { get; set; }
    }
    public class BookCreateDtoValidator : AbstractValidator<BookCreateDto>
    {
        public BookCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Color)
                .NotEmpty().WithMessage("Name is required");
        }
    }
}
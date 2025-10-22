using Api_ManyToMany_Task.DTOs.Book;

namespace Api_ManyToMany_Task.Services.Interfaces
{
    public interface IBookService
    {
        Task CreateAsync(BookCreateDto model);
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto> GetById(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id,BookEditDto model);
        Task<IEnumerable<BookDto>> SearchByNameAsync(string name);
        Task<IEnumerable<BookDto>> FilterByColorAsync(string color);
        Task<IEnumerable<BookDto>> FilterByAuthorAsync(string author);
    }
}

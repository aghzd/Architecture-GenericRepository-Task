using Api_ManyToMany_Task.DTOs.Author;

namespace Api_ManyToMany_Task.Services.Interfaces
{
    public interface IAuthorService
    {
        Task CreateAsync(AuthorCreateDto model);
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<AuthorDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id,AuthorEditDto request);
        Task<IEnumerable<AuthorDto>> SearchByNameAsync(string name);
    }
}

using Api_ManyToMany_Task.Data;
using Api_ManyToMany_Task.DTOs.Author;
using Api_ManyToMany_Task.Helpers.Exceptions;
using Api_ManyToMany_Task.Models;
using Api_ManyToMany_Task.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api_ManyToMany_Task.Services
{
    public class AuthorService:IAuthorService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public AuthorService(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task CreateAsync(AuthorCreateDto model)
        {
            var author = _mapper.Map<Author>(model);
            await _context.AddAsync(author);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) throw new NotFoundException("Author not found");

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, AuthorEditDto request)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) throw new NotFoundException("Author not found");

            _mapper.Map(request,author);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _context.Authors.Include(a=>a.BookAuthors)
                                          .ThenInclude(a=>a.Book).ToListAsync();
            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }

        public async Task<AuthorDto> GetByIdAsync(int id)
        {
            var author = await _context.Authors.Include(a=>a.BookAuthors)
                                               .ThenInclude (a=>a.Book).FirstOrDefaultAsync(a=>a.Id==id);
            if (author == null) throw new NotFoundException("Author not found");

            return _mapper.Map<AuthorDto>(author);
        }

        public async Task<IEnumerable<AuthorDto>> SearchByNameAsync(string name)
        {
            var authors = await _context.Authors.Include(a => a.BookAuthors)
                                               .ThenInclude(a => a.Book).Where(a=>a.Name.Contains(name)).ToListAsync();

            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }
    }
}
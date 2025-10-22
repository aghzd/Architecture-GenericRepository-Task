using Api_ManyToMany_Task.Data;
using Api_ManyToMany_Task.DTOs.Book;
using Api_ManyToMany_Task.Helpers.Exceptions;
using Api_ManyToMany_Task.Models;
using Api_ManyToMany_Task.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api_ManyToMany_Task.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public BookService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task CreateAsync(BookCreateDto model)
        {
            var book = _mapper.Map<Book>(model);
            foreach (var authorId in model.AuthorIds)
            {
                var author = await _context.Authors.FindAsync(authorId);
                if (author == null) throw new NotFoundException($"Author {authorId} not found");
                book.BookAuthors.Add(new BookAuthor
                {
                    AuthorId = authorId,
                });
            }
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.Include(b => b.BookAuthors)
                                               .ThenInclude(b => b.Author)
                                               .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) throw new NotFoundException($"Book {id} not found");

             _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id,BookEditDto model)
        {
            var book = await _context.Books.Include(b => b.BookAuthors)
                                            .ThenInclude(b => b.Author)
                                            .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) throw new NotFoundException($"Book {id} not found");
             
            _mapper.Map(model, book);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BookDto>> FilterByAuthorAsync(string author)
        {
            var books = await _context.Books.Include(b => b.BookAuthors)
                                            .ThenInclude(b => b.Author)
                                            .Where(b => b.BookAuthors.Any(ba => ba.Author.Name == author)).ToListAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<IEnumerable<BookDto>> FilterByColorAsync(string color)
        {
            var books = await _context.Books.Include(b => b.BookAuthors)
                                            .ThenInclude(b => b.Author)
                                            .Where(b => b.Color == color).ToListAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _context.Books.Include(b=>b.BookAuthors)
                                            .ThenInclude(b=>b.Author).ToListAsync();
            return  _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto> GetById(int id)
        {
            var book = await _context.Books.Include(b => b.BookAuthors)
                                            .ThenInclude(b => b.Author)
                                            .FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) throw new NotFoundException($"Book {id} not found");
            return  _mapper.Map<BookDto>(book);
        }

        public async Task<IEnumerable<BookDto>> SearchByNameAsync(string name)
        {
            var book = await _context.Books.Include(b => b.BookAuthors)
                                            .ThenInclude(b => b.Author)
                                            .Where(b => b.Name.Contains(name)).ToListAsync();
            return _mapper.Map<IEnumerable<BookDto>>(book);
        }
    }
}

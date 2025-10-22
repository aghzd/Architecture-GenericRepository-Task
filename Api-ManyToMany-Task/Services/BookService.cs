using Api_ManyToMany_Task.Data;
using Api_ManyToMany_Task.Services.Interfaces;

namespace Api_ManyToMany_Task.Services
{
    public class BookService:IBookService
    {
        private readonly AppDbContext _context;
        public BookService(AppDbContext context)
        {
            _context = context;
        }
    }
}

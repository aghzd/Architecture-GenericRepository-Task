using Api_ManyToMany_Task.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_ManyToMany_Task.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
    }
}

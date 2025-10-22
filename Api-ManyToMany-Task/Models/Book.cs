namespace Api_ManyToMany_Task.Models
{
    public class Book:BaseEntity
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; }
    }
}
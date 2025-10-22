namespace Api_ManyToMany_Task.Models
{
    public class Author:BaseEntity
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; }
    }
}
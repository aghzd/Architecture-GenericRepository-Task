namespace Api_ManyToMany_Task.DTOs.Book
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public List<string> Authors { get; set; }
    }
}

namespace Api_ManyToMany_Task.DTOs.Author
{
    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<string> Books { get; set; }
    }
}

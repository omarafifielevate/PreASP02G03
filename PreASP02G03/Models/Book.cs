namespace PreASP02G03.Models
{
    public class Book
    {
        public Book(int id, string title)
        {
            Id = id;
            Title = title;
        }

        public int Id { get; set; }
        public string Title { get; set; }
    }
}

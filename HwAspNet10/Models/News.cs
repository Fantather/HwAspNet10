namespace HwAspNet10.Models
{
    public class News(string title, string text, string author)
    {
        public string Title { get; set; } = title;
        public string Text { get; set; } = text;
        public string Author { get; set; } = author;
    }
}

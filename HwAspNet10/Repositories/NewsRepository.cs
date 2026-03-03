using HwAspNet10.Models;

namespace HwAspNet10.Repositories
{
    public class NewsRepository
    {
        private readonly List<News> _news = [
            new News("News 1", "Some text with news", "Unknown, but perfect author"),
            new News("News 2", "Some text with news", "Unknown, but perfect author"),
            new News("News 3", "Some text with news", "Unknown, but perfect author"),
            new News("News 4", "Some text with news", "Unknown, but perfect author"),
        ];
        public IEnumerable<News> GetAll() => _news;
    }
}

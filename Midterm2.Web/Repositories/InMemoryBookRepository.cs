using Midterm2.Web.Models;

namespace Midterm2.Web.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private readonly object _lock = new();
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "Vepkhistkaosani", Author = "Shota Rustaveli", Year = 1200, Price = 35m },
        new Book { Id = 2, Title = "Clean Code", Author = "Robert C. Martin", Year = 2008, Price = 89.90m },
        new Book { Id = 3, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Year = 1999, Price = 75.50m },
        new Book { Id = 4, Title = "Refactoring", Author = "Martin Fowler", Year = 2018, Price = 82m },
        new Book { Id = 5, Title = "Clean Architecture", Author = "Robert C. Martin", Year = 2017, Price = 95m }
    };

    public IEnumerable<Book> GetAll(string? search)
    {
        lock (_lock)
        {
            IEnumerable<Book> query = _books;
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
            return query.OrderBy(b => b.Title).Select(Copy).ToList();
        }
    }

    public Book? GetById(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            return book == null ? null : Copy(book);
        }
    }

    public void Add(Book book)
    {
        lock (_lock)
        {
            book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
            _books.Add(Copy(book));
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            return book != null && _books.Remove(book);
        }
    }

    private static Book Copy(Book b) => new() { Id = b.Id, Title = b.Title,
        Author = b.Author, Year = b.Year, Price = b.Price };
}

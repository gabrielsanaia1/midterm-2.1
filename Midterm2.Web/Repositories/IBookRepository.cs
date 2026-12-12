using Midterm2.Web.Models;

namespace Midterm2.Web.Repositories;

public interface IBookRepository
{
    IEnumerable<Book> GetAll(string? search);
    Book? GetById(int id);
    void Add(Book book);
    bool Delete(int id);
}

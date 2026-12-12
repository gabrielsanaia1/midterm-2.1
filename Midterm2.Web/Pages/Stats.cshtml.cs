using Microsoft.AspNetCore.Mvc.RazorPages;
using Midterm2.Web.Models;
using Midterm2.Web.Repositories;

namespace Midterm2.Web.Pages;

public class StatsModel : PageModel
{
    private readonly IBookRepository _repository;
    public StatsModel(IBookRepository repository) => _repository = repository;
    public int TotalBooks { get; private set; }
    public decimal AveragePrice { get; private set; }
    public Book? Oldest { get; private set; }
    public Book? Newest { get; private set; }
    public List<AuthorStat> ByAuthor { get; private set; } = new();
    public record AuthorStat(string Author, int Count);

    public void OnGet()
    {
        var books = _repository.GetAll(null).ToList();
        TotalBooks = books.Count;
        AveragePrice = books.Count == 0 ? 0 : books.Average(b => b.Price);
        Oldest = books.OrderBy(b => b.Year).FirstOrDefault();
        Newest = books.OrderByDescending(b => b.Year).FirstOrDefault();
        ByAuthor = books.GroupBy(b => b.Author)
            .Select(g => new AuthorStat(g.Key, g.Count()))
            .OrderByDescending(a => a.Count).ThenBy(a => a.Author).ToList();
    }
}

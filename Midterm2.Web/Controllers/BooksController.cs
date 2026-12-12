using Microsoft.AspNetCore.Mvc;
using Midterm2.Web.Models;
using Midterm2.Web.Repositories;

namespace Midterm2.Web.Controllers;

public class BooksController : Controller
{
    private readonly IBookRepository _repository;
    public BooksController(IBookRepository repository) => _repository = repository;

    public IActionResult Index(string? search)
    {
        ViewData["Search"] = search;
        return View(_repository.GetAll(search));
    }

    public IActionResult Details(int id)
    {
        var book = _repository.GetById(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Book book)
    {
        if (!ModelState.IsValid) return View(book);
        _repository.Add(book);
        TempData["Message"] = $"Added: {book.Title}";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var book = _repository.GetById(id);
        if (book == null || !_repository.Delete(id)) return NotFound();
        TempData["Message"] = $"Deleted: {book.Title}";
        return RedirectToAction(nameof(Index));
    }
}

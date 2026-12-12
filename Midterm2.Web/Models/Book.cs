using System.ComponentModel.DataAnnotations;

namespace Midterm2.Web.Models;

public class Book
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required, StringLength(60)]
    public string Author { get; set; } = string.Empty;
    [Range(1000, 2026)]
    public int Year { get; set; }
    [Range(0.01, 1000)]
    public decimal Price { get; set; }
}

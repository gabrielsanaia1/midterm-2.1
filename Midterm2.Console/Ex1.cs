using Microsoft.EntityFrameworkCore;

namespace Midterm2.ConsoleApp;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}

public class StoreContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=store.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().Property(c => c.Name).IsRequired().HasMaxLength(50);
        modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
        modelBuilder.Entity<Product>().Property(p => p.Name).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Product>().HasOne(p => p.Category)
            .WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
    }
}

public static class Ex1
{
    public static void Seed(StoreContext db)
    {
        db.Categories.AddRange(
            new Category { Name = "Laptops", Products = new() {
                new Product { Name = "Dell XPS 13", Price = 3200m, Stock = 5 },
                new Product { Name = "Lenovo ThinkPad", Price = 2800m, Stock = 0 },
                new Product { Name = "MacBook Air", Price = 3500m, Stock = 3 } } },
            new Category { Name = "Phones", Products = new() {
                new Product { Name = "iPhone 15", Price = 2900m, Stock = 7 },
                new Product { Name = "Galaxy S24", Price = 2600m, Stock = 4 } } },
            new Category { Name = "Accessories", Products = new() {
                new Product { Name = "USB-C Cable", Price = 25.50m, Stock = 100 },
                new Product { Name = "Mouse", Price = 45m, Stock = 0 },
                new Product { Name = "Keyboard", Price = 120m, Stock = 15 } } },
            new Category { Name = "Tablets" });
        db.SaveChanges();
    }

    public static void Run(StoreContext db)
    {
        System.Console.WriteLine("-- 1 --");
        // SQLite does not support ordering decimal directly; cast to REAL in SQL.
        var available = db.Products.Where(p => p.Stock > 0 && (double)p.Price > 1000)
            .OrderByDescending(p => (double)p.Price).ToList();
        foreach (var p in available)
            System.Console.WriteLine($"{p.Name,-16}{p.Price:F2}");

        System.Console.WriteLine("\n-- 2 --");
        var all = db.Products.OrderBy(p => p.Category.Name).ThenBy(p => p.Name)
            .Select(p => new { Category = p.Category.Name, p.Name }).ToList();
        foreach (var p in all)
            System.Console.WriteLine($"{p.Category} {p.Name}");

        System.Console.WriteLine("\n-- 3 --");
        // Aggregation runs in the database: GroupBy, Count, Average and Sum are
        // translated into SQL GROUP BY, COUNT, AVG and SUM before ToList().
        // Casting decimal to double allows SQLite to use its native REAL arithmetic.
        var stats = db.Products.GroupBy(p => p.Category.Name)
            .Select(g => new { Category = g.Key, Count = g.Count(),
                AvgPrice = g.Average(p => (double)p.Price),
                StockValue = g.Sum(p => (double)p.Price * p.Stock) })
            .OrderBy(s => s.Category).ToList();
        System.Console.WriteLine("Category     Count   Avg price  Stock value");
        foreach (var s in stats)
            System.Console.WriteLine($"{s.Category,-13}{s.Count,5}{s.AvgPrice,12:F2}{s.StockValue,13:F2}");

        System.Console.WriteLine("\n-- 4 --");
        foreach (var c in db.Categories.Where(c => !c.Products.Any()).OrderBy(c => c.Name))
            System.Console.WriteLine(c.Name);

        System.Console.WriteLine("\n-- 5 --");
        var accessories = db.Products.Where(p => p.Category.Name == "Accessories").ToList();
        foreach (var p in accessories) p.Price *= 0.90m;
        System.Console.WriteLine($"Saved: {db.SaveChanges()}");
        foreach (var p in db.Products.Where(p => p.Category.Name == "Accessories").OrderBy(p => p.Name))
            System.Console.WriteLine($"{p.Name,-12}{p.Price,8:F2}");

        System.Console.WriteLine("\n-- 6 --");
        var outOfStock = db.Products.Where(p => p.Stock == 0).ToList();
        db.Products.RemoveRange(outOfStock);
        System.Console.WriteLine($"Deleted: {db.SaveChanges()}");
        System.Console.WriteLine($"Products left: {db.Products.Count()}");
    }
}

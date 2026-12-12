using System.Globalization;
using Midterm2.ConsoleApp;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
using var db = new StoreContext();
db.Database.EnsureDeleted();
db.Database.EnsureCreated();
Ex1.Seed(db);
if (args.Contains("--seed-only"))
{
    Console.WriteLine("Seeded store.db. Ready for screenshots.");
    return;
}
Ex1.Run(db);

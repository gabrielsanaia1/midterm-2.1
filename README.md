# Midterm 2

Two projects targeting .NET 8. Run from this directory with the .NET 8 SDK installed.

## Exercise 1 - EF Core and LINQ

```sh
dotnet run --project Midterm2.Console
```

SQLite creates `store.db` in the working directory. Every run deletes and recreates this exercise database. For a screenshot showing all initial rows, run:

```sh
dotnet run --project Midterm2.Console -- --seed-only
```

Open `store.db` in a SQLite browser and view the Categories (4 rows) and Products (8 rows) tables. Run the regular command to see all six query outputs, including 3 saved, 2 deleted, 6 remaining. SQLite uses REAL casts for sorting and aggregating decimal prices; this is sufficient for the supplied sample, but exact monetary aggregation in a production system should use a suitable exact numeric representation/provider.

## Exercise 2 - MVC and Razor Pages

```sh
dotnet run --project Midterm2.Web -- --urls http://localhost:5080
```

Open http://localhost:5080/Books and http://localhost:5080/Stats. In-memory data resets on restart.

Manual checks: search MARTIN (3 books), details ID 2 (Clean Code), details ID 99 (404), invalid Create (validation errors), valid Create (redirect and message), Delete (POST and message), initial Stats (5 books, average 75.48).

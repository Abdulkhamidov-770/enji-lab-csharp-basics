using Library.Core;

// Kichik namoyish: hamma qadamlar yozilgach `dotnet run --project src/Library.App` ishlaydi.
// Undan oldin birinchi yozilmagan metod "TODO ..." xabari bilan to‘xtaydi.

var library = new LibraryService(new SampleCatalog());

library.AddMember(new Member(1, "Aziza", "aziza@example.com"));
library.AddMember(new Member(2, "Bobur"));

var report = await library.ImportManyAsync(["demo-001", "demo-002", "demo-003", "demo-404"]);
Console.WriteLine($"Import: {report.Imported.Count} ta kitob, topilmadi: {string.Join(", ", report.NotFound)}");

library.Lend("demo-001", memberId: 1);
library.Lend("demo-002", memberId: 1);
library.Lend("demo-003", memberId: 2);
library.Return("demo-003");

Console.WriteLine();
Console.WriteLine("\"design\" bo‘yicha qidiruv:");
foreach (var book in library.Search("design"))
{
    Console.WriteLine($"  {book.DisplayTitle} ({book.Author}, {book.Year})");
}

Console.WriteLine();
Console.WriteLine("Faol ijaralar:");
foreach (var row in library.TopBorrowers(count: 5))
{
    Console.WriteLine($"  {row.Member.Name}: {row.ActiveLoans} ta");
}

/// <summary>Namoyish uchun xotiradagi katalog.</summary>
internal sealed class SampleCatalog : ICatalog
{
    private static readonly Dictionary<string, Book> Books = new()
    {
        ["demo-001"] = new("demo-001", "Domain-Driven Design", "Eric Evans", 2003,
            "Tackling Complexity in the Heart of Software"),
        ["demo-002"] = new("demo-002", "Designing Data-Intensive Applications", "Martin Kleppmann", 2017),
        ["demo-003"] = new("demo-003", "Refactoring", "Martin Fowler", 1999),
    };

    public async Task<Book?> FindAsync(string isbn, CancellationToken cancellationToken = default)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken); // tarmoq kechikishi
        return Books.GetValueOrDefault(isbn);
    }
}

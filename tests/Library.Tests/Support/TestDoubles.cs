using Library.Core;

namespace Library.Tests.Support;

/// <summary>Testda "bugun"ni boshqarish uchun soat.</summary>
public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    private DateTimeOffset _now = now;

    public override DateTimeOffset GetUtcNow() => _now;

    public void AdvanceDays(int days) => _now = _now.AddDays(days);
}

/// <summary>Xotiradagi katalog: so‘rovlarni yozib boradi va bekor qilishni hurmat qiladi.</summary>
public sealed class FakeCatalog(params Book[] books) : ICatalog
{
    private readonly Dictionary<string, Book> _books = books.ToDictionary(b => b.Isbn);
    private readonly List<string> _requests = [];

    public IReadOnlyList<string> Requests
    {
        get
        {
            lock (_requests) return [.. _requests];
        }
    }

    public async Task<Book?> FindAsync(string isbn, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_requests) _requests.Add(isbn);
        await Task.Delay(TimeSpan.FromMilliseconds(5), cancellationToken);
        return _books.GetValueOrDefault(isbn);
    }
}

/// <summary>
/// Hamma <paramref name="expected"/> so‘rov boshlangandagina javob beradi. So‘rovlar
/// ketma-ket yuborilsa, birinchisi kutib qoladi va 2 soniyadan keyin TimeoutException.
/// </summary>
public sealed class GateCatalog(int expected, params Book[] books) : ICatalog
{
    private readonly TaskCompletionSource _allStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _started;

    public async Task<Book?> FindAsync(string isbn, CancellationToken cancellationToken = default)
    {
        if (Interlocked.Increment(ref _started) == expected) _allStarted.TrySetResult();
        await _allStarted.Task.WaitAsync(TimeSpan.FromSeconds(2), cancellationToken);
        return books.FirstOrDefault(b => b.Isbn == isbn);
    }
}

public static class Sample
{
    /// <summary>2026-yil 2-mart, 09:00 UTC.</summary>
    public static DateTimeOffset Now => new(2026, 3, 2, 9, 0, 0, TimeSpan.Zero);

    public static DateOnly Today => DateOnly.FromDateTime(Now.UtcDateTime);

    public static readonly Book Ddd = new("978-0321125217", "Domain-Driven Design", "Eric Evans", 2003,
        "Tackling Complexity in the Heart of Software");
    public static readonly Book Ddia = new("978-1449373320", "Designing Data-Intensive Applications", "Martin Kleppmann", 2017);
    public static readonly Book Refactoring = new("978-0201485677", "Refactoring", "Martin Fowler", 1999,
        "Improving the Design of Existing Code");
    public static readonly Book Peaa = new("978-0321127426", "Patterns of Enterprise Application Architecture", "Martin Fowler", 2002);

    public static readonly Member Aziza = new(1, "Aziza", "aziza@example.com");
    public static readonly Member Bobur = new(2, "Bobur");
    public static readonly Member Dilnoza = new(3, "Dilnoza");

    /// <summary>To‘rt kitob va uch a’zo bilan kutubxona.</summary>
    public static LibraryService Library(FixedClock? clock = null, ICatalog? catalog = null)
    {
        var library = new LibraryService(catalog ?? new FakeCatalog(), clock ?? new FixedClock(Now));
        foreach (var book in new[] { Ddd, Ddia, Refactoring, Peaa }) library.AddBook(book);
        foreach (var member in new[] { Aziza, Bobur, Dilnoza }) library.AddMember(member);
        return library;
    }
}

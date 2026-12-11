using Library.Core;
using Library.Tests.Support;

namespace Library.Tests;

public class ImportTests
{
    private static LibraryService Empty(ICatalog catalog) => new(catalog, new FixedClock(Sample.Now));

    [Fact(DisplayName = "5. ImportAsync: katalogdagi kitob qo‘shiladi")]
    public async Task ImportAddsBook()
    {
        var catalog = new FakeCatalog(Sample.Ddd);
        var library = Empty(catalog);

        var book = await library.ImportAsync(Sample.Ddd.Isbn);

        Assert.Equal(Sample.Ddd, book);
        Assert.Equal(Sample.Ddd, library.FindBook(Sample.Ddd.Isbn));
        Assert.Equal([Sample.Ddd.Isbn], catalog.Requests);
    }

    [Fact(DisplayName = "5. ImportAsync: bor kitob uchun katalog chaqirilmaydi")]
    public async Task ImportSkipsKnownBook()
    {
        var catalog = new FakeCatalog(Sample.Ddd);
        var library = Empty(catalog);
        library.AddBook(Sample.Ddd);

        Assert.Equal(Sample.Ddd, await library.ImportAsync(Sample.Ddd.Isbn));
        Assert.Empty(catalog.Requests);
    }

    [Fact(DisplayName = "5. ImportAsync: katalogda yo‘q kitob")]
    public async Task ImportMissingBookThrows()
    {
        var library = Empty(new FakeCatalog());

        var error = await Assert.ThrowsAsync<BookNotFoundException>(() => library.ImportAsync("yo‘q"));
        Assert.Equal("yo‘q", error.Isbn);
        Assert.Empty(library.Books);
    }

    [Fact(DisplayName = "5. ImportAsync: CancellationToken katalogga uzatiladi")]
    public async Task ImportPassesCancellationToken()
    {
        var library = Empty(new FakeCatalog(Sample.Ddd));
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => library.ImportAsync(Sample.Ddd.Isbn, cts.Token));
        Assert.Empty(library.Books);
    }

    [Fact(DisplayName = "5. ImportManyAsync: topilgan va topilmaganlar kirish tartibida")]
    public async Task ImportManyReportsInInputOrder()
    {
        var catalog = new FakeCatalog(Sample.Ddd, Sample.Ddia, Sample.Refactoring);
        var library = Empty(catalog);
        library.AddBook(Sample.Refactoring);

        var report = await library.ImportManyAsync(
            ["yo‘q-1", Sample.Ddia.Isbn, Sample.Refactoring.Isbn, Sample.Ddd.Isbn, Sample.Ddia.Isbn, "yo‘q-2"]);

        Assert.Equal([Sample.Ddia, Sample.Ddd], report.Imported);
        Assert.Equal(["yo‘q-1", "yo‘q-2"], report.NotFound);
        Assert.Equal(3, library.Books.Count);
        Assert.Equal(4, catalog.Requests.Count); // takror va bor kitob so‘ralmaydi
    }

    [Fact(DisplayName = "5. ImportManyAsync: katalog so‘rovlari parallel yuboriladi")]
    public async Task ImportManyRunsConcurrently()
    {
        var library = Empty(new GateCatalog(3, Sample.Ddd, Sample.Ddia, Sample.Refactoring));

        ImportReport report;
        try
        {
            report = await library.ImportManyAsync([Sample.Ddd.Isbn, Sample.Ddia.Isbn, Sample.Refactoring.Isbn]);
        }
        catch (TimeoutException)
        {
            Assert.Fail("So‘rovlar ketma-ket yuborildi: hammasini boshlab, keyin Task.WhenAll bilan kuting.");
            return;
        }

        Assert.Equal([Sample.Ddd, Sample.Ddia, Sample.Refactoring], report.Imported);
    }

    [Fact(DisplayName = "5. ImportManyAsync: bo‘sh ro‘yxat")]
    public async Task ImportManyWithNothing()
    {
        var report = await Empty(new FakeCatalog()).ImportManyAsync([]);

        Assert.Empty(report.Imported);
        Assert.Empty(report.NotFound);
    }
}

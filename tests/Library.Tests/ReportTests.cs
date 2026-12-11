using Library.Core;
using Library.Tests.Support;

namespace Library.Tests;

public class ReportTests
{
    [Fact(DisplayName = "4. Search: sarlavha, kichik sarlavha va muallif bo‘yicha, registrsiz")]
    public void SearchMatchesTitleSubtitleAndAuthor()
    {
        var library = Sample.Library();

        Assert.Equal([Sample.Ddia, Sample.Ddd, Sample.Refactoring], library.Search("DESIGN"));
        Assert.Equal([Sample.Peaa, Sample.Refactoring], library.Search("  fowler "));
        Assert.Equal([Sample.Ddd], library.Search("complexity"));
    }

    [Theory(DisplayName = "4. Search: bo‘sh so‘rov bo‘sh ro‘yxat")]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyQueryReturnsNothing(string query)
    {
        Assert.Empty(Sample.Library().Search(query));
    }

    [Fact(DisplayName = "4. Search: teng sarlavhalar yil bo‘yicha")]
    public void SearchOrdersByTitleThenYear()
    {
        var library = Sample.Library();
        var second = Sample.Refactoring with { Isbn = "978-0134757599", Year = 2018, Subtitle = null };
        library.AddBook(second);

        Assert.Equal([Sample.Refactoring, second], library.Search("refactoring"));
    }

    [Fact(DisplayName = "4. Overdue: faqat muddati o‘tgan faol ijaralar, eng eskisi birinchi")]
    public void OverdueLoans()
    {
        var clock = new FixedClock(Sample.Now);
        var library = Sample.Library(clock);
        library.Lend(Sample.Ddia.Isbn, Sample.Aziza.Id);
        clock.AdvanceDays(2);
        library.Lend(Sample.Ddd.Isbn, Sample.Bobur.Id);
        library.Lend(Sample.Refactoring.Isbn, Sample.Dilnoza.Id);

        clock.AdvanceDays(20);
        library.Return(Sample.Refactoring.Isbn);
        library.Lend(Sample.Peaa.Isbn, Sample.Dilnoza.Id); // yangi, muddati o‘tmagan

        var overdue = library.Overdue();
        Assert.Equal([Sample.Ddia.Isbn, Sample.Ddd.Isbn], overdue.Select(l => l.Isbn));
    }

    [Fact(DisplayName = "4. BooksPerAuthor: muallif bo‘yicha guruhlash")]
    public void BooksPerAuthor()
    {
        var counts = Sample.Library().BooksPerAuthor();

        Assert.Equal(3, counts.Count);
        Assert.Equal(2, counts["Martin Fowler"]);
        Assert.Equal(1, counts["Eric Evans"]);
        Assert.Equal(1, counts["Martin Kleppmann"]);
    }

    [Fact(DisplayName = "4. TopBorrowers: ko‘p faol ijara birinchi, teng bo‘lsa ism bo‘yicha")]
    public void TopBorrowers()
    {
        var library = Sample.Library();
        library.Lend(Sample.Ddd.Isbn, Sample.Bobur.Id);
        library.Lend(Sample.Ddia.Isbn, Sample.Dilnoza.Id);
        library.Lend(Sample.Refactoring.Isbn, Sample.Dilnoza.Id);
        library.Lend(Sample.Peaa.Isbn, Sample.Aziza.Id);
        library.Return(Sample.Peaa.Isbn); // Azizada faol ijara qolmadi

        Assert.Equal(
            [new MemberLoans(Sample.Dilnoza, 2), new MemberLoans(Sample.Bobur, 1)],
            library.TopBorrowers(5));
        Assert.Equal([new MemberLoans(Sample.Dilnoza, 2)], library.TopBorrowers(1));
    }

    [Fact(DisplayName = "4. TopBorrowers: teng sonda ism bo‘yicha tartib")]
    public void TopBorrowersTieBreak()
    {
        var library = Sample.Library();
        library.Lend(Sample.Ddd.Isbn, Sample.Dilnoza.Id);
        library.Lend(Sample.Ddia.Isbn, Sample.Bobur.Id);

        Assert.Equal([Sample.Bobur, Sample.Dilnoza], library.TopBorrowers(5).Select(r => r.Member));
    }

    [Theory(DisplayName = "4. TopBorrowers: count musbat bo‘lishi kerak")]
    [InlineData(0)]
    [InlineData(-1)]
    public void TopBorrowersRequiresPositiveCount(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Sample.Library().TopBorrowers(count));
    }
}

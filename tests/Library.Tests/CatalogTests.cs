using Library.Core;
using Library.Tests.Support;

namespace Library.Tests;

public class CatalogTests
{
    private static LibraryService Empty() => new(new FakeCatalog(), new FixedClock(Sample.Now));

    [Fact(DisplayName = "2. AddBook va FindBook: qo‘shilgan kitob topiladi")]
    public void AddAndFindBook()
    {
        var library = Empty();
        library.AddBook(Sample.Ddd);

        Assert.Equal(Sample.Ddd, library.FindBook(Sample.Ddd.Isbn));
        Assert.Single(library.Books);
    }

    [Fact(DisplayName = "2. FindBook: yo‘q kitob uchun null, xato emas")]
    public void FindMissingBookReturnsNull()
    {
        Assert.Null(Empty().FindBook("yo‘q"));
    }

    [Fact(DisplayName = "2. AddBook: bir ISBN ikki marta qo‘shilmaydi")]
    public void DuplicateIsbnIsRejected()
    {
        var library = Empty();
        library.AddBook(Sample.Ddd);

        Assert.ThrowsAny<ArgumentException>(() => library.AddBook(Sample.Ddd with { Title = "Boshqa nom" }));
        Assert.Equal("Domain-Driven Design", library.FindBook(Sample.Ddd.Isbn)?.Title);
    }

    [Theory(DisplayName = "2. AddBook: noto‘g‘ri kitob rad etiladi")]
    [InlineData("", "Sarlavha", "Muallif", 2020)]
    [InlineData("  ", "Sarlavha", "Muallif", 2020)]
    [InlineData("1", "", "Muallif", 2020)]
    [InlineData("1", "Sarlavha", " ", 2020)]
    [InlineData("1", "Sarlavha", "Muallif", 1449)]
    [InlineData("1", "Sarlavha", "Muallif", 2028)]
    public void InvalidBookIsRejected(string isbn, string title, string author, int year)
    {
        var library = Empty(); // bugun: 2026 yil, shuning uchun 2027 mumkin, 2028 yo‘q
        Assert.ThrowsAny<ArgumentException>(() => library.AddBook(new Book(isbn, title, author, year)));
        Assert.Empty(library.Books);
    }

    [Fact(DisplayName = "2. AddBook: keyingi yil nashri qabul qilinadi")]
    public void NextYearIsAllowed()
    {
        var library = Empty();
        library.AddBook(new Book("1", "Sarlavha", "Muallif", 2027));
        Assert.Single(library.Books);
    }

    [Fact(DisplayName = "2. AddMember va FindMember")]
    public void AddAndFindMember()
    {
        var library = Empty();
        library.AddMember(Sample.Bobur);

        Assert.Equal(Sample.Bobur, library.FindMember(Sample.Bobur.Id));
        Assert.Null(library.FindMember(99));
    }

    [Fact(DisplayName = "2. AddMember: email ixtiyoriy, lekin berilsa @ bo‘lishi kerak")]
    public void MemberEmailIsValidated()
    {
        var library = Empty();
        library.AddMember(new Member(1, "Aziza", "aziza@example.com"));
        library.AddMember(new Member(2, "Bobur", null));

        Assert.ThrowsAny<ArgumentException>(() => library.AddMember(new Member(3, "Dilnoza", "dilnoza.example.com")));
        Assert.Equal(2, library.Members.Count);
    }

    [Fact(DisplayName = "2. AddMember: bo‘sh ism va takroriy Id rad etiladi")]
    public void InvalidMemberIsRejected()
    {
        var library = Empty();
        library.AddMember(Sample.Aziza);

        Assert.ThrowsAny<ArgumentException>(() => library.AddMember(new Member(2, "  ")));
        Assert.ThrowsAny<ArgumentException>(() => library.AddMember(Sample.Aziza with { Name = "Boshqa" }));
        Assert.Single(library.Members);
    }
}

namespace Library.Core;

/// <summary>
/// Kutubxona hisobi: kitoblar, a’zolar va ijaralar xotirada saqlanadi.
/// "TODO" deb belgilangan metodlarni yozing; spetsifikatsiya izohlarda va testlarda.
/// Vaqt <see cref="TimeProvider"/> orqali olinadi, shuning uchun testlar "bugun"ni boshqara oladi.
/// </summary>
public sealed class LibraryService
{
    /// <summary>Ijara muddati, kun.</summary>
    public const int LoanDays = 14;

    /// <summary>Bir a’zodagi faol ijaralar chegarasi.</summary>
    public const int MaxActiveLoans = 3;

    /// <summary>Eng eski qabul qilinadigan nashr yili (bosma kitob).</summary>
    public const int MinYear = 1450;

    private readonly ICatalog _catalog;
    private readonly TimeProvider _clock;
    private readonly Dictionary<string, Book> _books = [];
    private readonly Dictionary<int, Member> _members = [];
    private readonly List<Loan> _loans = [];

    public LibraryService(ICatalog catalog, TimeProvider? clock = null)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _clock = clock ?? TimeProvider.System;
    }

    public IReadOnlyCollection<Book> Books => _books.Values;
    public IReadOnlyCollection<Member> Members => _members.Values;
    public IReadOnlyList<Loan> Loans => _loans;

    /// <summary>Bugungi sana (UTC).</summary>
    public DateOnly Today => DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);

    // -------------------------------------------------------------------------
    // 2-qadam. Kitob va a’zolar
    // -------------------------------------------------------------------------

    /// <summary>
    /// Kitob qo‘shadi. Xatolar (hammasi <see cref="ArgumentException"/> yoki undan meros):
    /// ISBN yoki sarlavha bo‘sh; muallif bo‘sh; yil <see cref="MinYear"/> dan kichik yoki
    /// keyingi yildan katta; shu ISBN bilan kitob allaqachon bor.
    /// </summary>
    public void AddBook(Book book) => throw new NotImplementedException("TODO 2-qadam: AddBook");

    /// <summary>
    /// A’zo qo‘shadi. Xatolar (<see cref="ArgumentException"/>): ism bo‘sh; email berilgan,
    /// lekin unda "@" yo‘q; shu Id bilan a’zo allaqachon bor.
    /// </summary>
    public void AddMember(Member member) => throw new NotImplementedException("TODO 2-qadam: AddMember");

    /// <summary>Kitobni ISBN bo‘yicha topadi; yo‘q bo‘lsa null (xato emas).</summary>
    public Book? FindBook(string isbn) => throw new NotImplementedException("TODO 2-qadam: FindBook");

    /// <summary>A’zoni Id bo‘yicha topadi; yo‘q bo‘lsa null.</summary>
    public Member? FindMember(int memberId) => throw new NotImplementedException("TODO 2-qadam: FindMember");

    // -------------------------------------------------------------------------
    // 3-qadam. Ijara
    // -------------------------------------------------------------------------

    /// <summary>
    /// Kitobni a’zoga beradi: <c>LoanedOn = Today</c>, <c>DueOn = Today + LoanDays</c>.
    /// Tekshiruvlar shu tartibda:
    /// kitob yo‘q → <see cref="BookNotFoundException"/>;
    /// a’zo yo‘q → <see cref="MemberNotFoundException"/>;
    /// kitob boshqa ijarada → <see cref="BookUnavailableException"/>;
    /// a’zoda muddati o‘tgan ijara bor yoki faol ijaralari <see cref="MaxActiveLoans"/> ta →
    /// <see cref="LoanNotAllowedException"/>.
    /// </summary>
    public Loan Lend(string isbn, int memberId) => throw new NotImplementedException("TODO 3-qadam: Lend");

    /// <summary>
    /// Kitobni qaytaradi: faol ijara <c>ReturnedOn = Today</c> bilan yangi nusxaga almashtiriladi
    /// va shu nusxa qaytariladi. Faol ijara yo‘q bo‘lsa <see cref="NotOnLoanException"/>.
    /// </summary>
    public Loan Return(string isbn) => throw new NotImplementedException("TODO 3-qadam: Return");

    // -------------------------------------------------------------------------
    // 4-qadam. LINQ hisobotlar
    // -------------------------------------------------------------------------

    /// <summary>
    /// Sarlavha, kichik sarlavha yoki muallifda so‘rov uchraydigan kitoblar (registrsiz).
    /// So‘rov chetidagi probellar hisobga olinmaydi; bo‘sh so‘rov bo‘sh ro‘yxat qaytaradi.
    /// Tartib: sarlavha (registrsiz), keyin yil.
    /// </summary>
    public IReadOnlyList<Book> Search(string query) => throw new NotImplementedException("TODO 4-qadam: Search");

    /// <summary>Muddati o‘tgan faol ijaralar: avval eng eski <c>DueOn</c>, keyin ISBN.</summary>
    public IReadOnlyList<Loan> Overdue() => throw new NotImplementedException("TODO 4-qadam: Overdue");

    /// <summary>Muallif → kitoblar soni.</summary>
    public IReadOnlyDictionary<string, int> BooksPerAuthor() =>
        throw new NotImplementedException("TODO 4-qadam: BooksPerAuthor");

    /// <summary>
    /// Faol ijarasi bor a’zolar: ko‘pi birinchi, teng bo‘lsa ism bo‘yicha; ko‘pi bilan
    /// <paramref name="count"/> ta. <paramref name="count"/> musbat bo‘lmasa
    /// <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    public IReadOnlyList<MemberLoans> TopBorrowers(int count) =>
        throw new NotImplementedException("TODO 4-qadam: TopBorrowers");

    // -------------------------------------------------------------------------
    // 5-qadam. Asinxron import
    // -------------------------------------------------------------------------

    /// <summary>
    /// Kitobni katalogdan olib qo‘shadi va qaytaradi. Kitob allaqachon bor bo‘lsa, katalog
    /// chaqirilmaydi. Katalogda yo‘q bo‘lsa <see cref="BookNotFoundException"/>.
    /// <paramref name="cancellationToken"/> katalogga uzatiladi.
    /// </summary>
    public Task<Book> ImportAsync(string isbn, CancellationToken cancellationToken = default) =>
        throw new NotImplementedException("TODO 5-qadam: ImportAsync");

    /// <summary>
    /// Bir nechta ISBN’ni import qiladi. Takrorlar bir marta so‘raladi; bor kitoblar
    /// so‘ralmaydi va hisobotga kirmaydi. Katalog so‘rovlari <b>parallel</b> yuboriladi
    /// (<see cref="Task.WhenAll(IEnumerable{Task})"/>), kitoblar esa keyin ketma-ket qo‘shiladi.
    /// </summary>
    public Task<ImportReport> ImportManyAsync(IEnumerable<string> isbns, CancellationToken cancellationToken = default) =>
        throw new NotImplementedException("TODO 5-qadam: ImportManyAsync");
}

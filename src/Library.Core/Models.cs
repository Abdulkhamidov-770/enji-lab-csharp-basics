namespace Library.Core;

/// <summary>Kitob. <see cref="Isbn"/> uning yagona kaliti.</summary>
public sealed record Book(string Isbn, string Title, string Author, int Year, string? Subtitle = null)
{
    /// <summary>
    /// 1-qadam. Kitob ro‘yxatlarda shunday ko‘rinadi: <c>"Title: Subtitle"</c>.
    /// <see cref="Subtitle"/> null, bo‘sh yoki faqat probellardan iborat bo‘lsa, faqat <c>Title</c>.
    /// Kichik sarlavha chetidagi probellar olib tashlanadi.
    /// </summary>
    public string DisplayTitle => throw new NotImplementedException("TODO 1-qadam: Book.DisplayTitle");
}

/// <summary>Kutubxona a’zosi. Email ixtiyoriy.</summary>
public sealed record Member(int Id, string Name, string? Email = null);

/// <summary>
/// Ijara. Record o‘zgarmaydi: kitob qaytarilganda yangi nusxa yaratiladi
/// (<c>loan with { ReturnedOn = ... }</c>), eskisi o‘z holicha qoladi.
/// </summary>
public sealed record Loan(string Isbn, int MemberId, DateOnly LoanedOn, DateOnly DueOn, DateOnly? ReturnedOn = null)
{
    /// <summary>1-qadam. Kitob hali qaytarilmagan bo‘lsa true.</summary>
    public bool IsActive => throw new NotImplementedException("TODO 1-qadam: Loan.IsActive");

    /// <summary>
    /// 1-qadam. Muddatdan necha kun o‘tgan. Qaytarilgan yoki muddati o‘tmagan ijara uchun 0.
    /// Qaytarish kuni <see cref="DueOn"/> ga teng bo‘lsa, kechikish yo‘q.
    /// </summary>
    public int DaysOverdue(DateOnly today) => throw new NotImplementedException("TODO 1-qadam: Loan.DaysOverdue");
}

/// <summary>Faol ijaralari bo‘yicha a’zo (hisobot qatori).</summary>
public sealed record MemberLoans(Member Member, int ActiveLoans);

/// <summary>Bir nechta kitobni import qilish natijasi; ikkala ro‘yxat ham kirish tartibida.</summary>
public sealed record ImportReport(IReadOnlyList<Book> Imported, IReadOnlyList<string> NotFound);

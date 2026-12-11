namespace Library.Core;

/// <summary>Kutubxona qoidasi buzilganda tashlanadigan xatolar uchun asos.</summary>
public abstract class LibraryException(string message) : Exception(message);

public sealed class BookNotFoundException(string isbn) : LibraryException($"Kitob topilmadi: {isbn}")
{
    public string Isbn { get; } = isbn;
}

public sealed class MemberNotFoundException(int memberId) : LibraryException($"A’zo topilmadi: {memberId}")
{
    public int MemberId { get; } = memberId;
}

/// <summary>Kitob hozir boshqa a’zoda.</summary>
public sealed class BookUnavailableException(string isbn) : LibraryException($"Kitob ijarada: {isbn}")
{
    public string Isbn { get; } = isbn;
}

/// <summary>A’zo yangi kitob ololmaydi: limit to‘lgan yoki muddati o‘tgan ijarasi bor.</summary>
public sealed class LoanNotAllowedException(int memberId, string reason) : LibraryException($"A’zo {memberId}: {reason}")
{
    public int MemberId { get; } = memberId;
}

/// <summary>Qaytarilayotgan kitob ijarada emas.</summary>
public sealed class NotOnLoanException(string isbn) : LibraryException($"Kitob ijarada emas: {isbn}")
{
    public string Isbn { get; } = isbn;
}

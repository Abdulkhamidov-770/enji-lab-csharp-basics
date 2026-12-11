using Library.Core;

namespace Library.Tests;

public class ModelTests
{
    private static readonly DateOnly Day = new(2026, 3, 2);

    [Fact(DisplayName = "1. DisplayTitle: kichik sarlavha ikki nuqta bilan qo‘shiladi")]
    public void DisplayTitleJoinsSubtitle()
    {
        var book = new Book("1", "Refactoring", "Martin Fowler", 1999, "  Improving the Design of Existing Code ");
        Assert.Equal("Refactoring: Improving the Design of Existing Code", book.DisplayTitle);
    }

    [Theory(DisplayName = "1. DisplayTitle: kichik sarlavha yo‘q yoki bo‘sh bo‘lsa faqat sarlavha")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DisplayTitleWithoutSubtitle(string? subtitle)
    {
        var book = new Book("1", "Refactoring", "Martin Fowler", 1999, subtitle);
        Assert.Equal("Refactoring", book.DisplayTitle);
    }

    [Fact(DisplayName = "1. Record’lar qiymat bo‘yicha teng, with esa yangi nusxa beradi")]
    public void RecordsHaveValueEquality()
    {
        var loan = new Loan("1", 1, Day, Day.AddDays(14));
        var same = new Loan("1", 1, Day, Day.AddDays(14));
        var returned = loan with { ReturnedOn = Day.AddDays(3) };

        Assert.Equal(loan, same);
        Assert.NotEqual(loan, returned);
        Assert.Null(loan.ReturnedOn);
    }

    [Fact(DisplayName = "1. IsActive: qaytarilmagan ijara faol")]
    public void IsActive()
    {
        var loan = new Loan("1", 1, Day, Day.AddDays(14));
        Assert.True(loan.IsActive);
        Assert.False((loan with { ReturnedOn = Day }).IsActive);
    }

    [Theory(DisplayName = "1. DaysOverdue: muddatdan o‘tgan kunlar, aks holda 0")]
    [InlineData(0, 0)]
    [InlineData(14, 0)]
    [InlineData(15, 1)]
    [InlineData(30, 16)]
    public void DaysOverdue(int daysLater, int expected)
    {
        var loan = new Loan("1", 1, Day, Day.AddDays(14));
        Assert.Equal(expected, loan.DaysOverdue(Day.AddDays(daysLater)));
    }

    [Fact(DisplayName = "1. DaysOverdue: qaytarilgan ijara kechikmaydi")]
    public void ReturnedLoanIsNotOverdue()
    {
        var loan = new Loan("1", 1, Day, Day.AddDays(14), ReturnedOn: Day.AddDays(20));
        Assert.Equal(0, loan.DaysOverdue(Day.AddDays(30)));
    }
}

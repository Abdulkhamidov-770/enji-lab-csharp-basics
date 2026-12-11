using Library.Core;
using Library.Tests.Support;

namespace Library.Tests;

public class LoanTests
{
    [Fact(DisplayName = "3. Lend: bugungi sana va 14 kunlik muddat")]
    public void LendCreatesLoan()
    {
        var library = Sample.Library();
        var loan = library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);

        Assert.Equal(new Loan(Sample.Ddd.Isbn, Sample.Aziza.Id, Sample.Today, Sample.Today.AddDays(14)), loan);
        Assert.Equal([loan], library.Loans);
    }

    [Fact(DisplayName = "3. Lend: yo‘q kitob yoki a’zo")]
    public void LendRequiresBookAndMember()
    {
        var library = Sample.Library();

        var book = Assert.Throws<BookNotFoundException>(() => library.Lend("yo‘q", Sample.Aziza.Id));
        Assert.Equal("yo‘q", book.Isbn);
        Assert.Throws<MemberNotFoundException>(() => library.Lend(Sample.Ddd.Isbn, 99));
        Assert.Empty(library.Loans);
    }

    [Fact(DisplayName = "3. Lend: band kitobni ikkinchi marta berib bo‘lmaydi")]
    public void BookCannotBeLentTwice()
    {
        var library = Sample.Library();
        library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);

        Assert.Throws<BookUnavailableException>(() => library.Lend(Sample.Ddd.Isbn, Sample.Bobur.Id));
        Assert.Single(library.Loans);
    }

    [Fact(DisplayName = "3. Lend: bir a’zoda ko‘pi bilan 3 ta faol ijara")]
    public void LoanLimit()
    {
        var library = Sample.Library();
        library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);
        library.Lend(Sample.Ddia.Isbn, Sample.Aziza.Id);
        library.Lend(Sample.Refactoring.Isbn, Sample.Aziza.Id);

        var error = Assert.Throws<LoanNotAllowedException>(() => library.Lend(Sample.Peaa.Isbn, Sample.Aziza.Id));
        Assert.Equal(Sample.Aziza.Id, error.MemberId);

        library.Return(Sample.Ddd.Isbn);
        library.Lend(Sample.Peaa.Isbn, Sample.Aziza.Id); // joy bo‘shadi
        Assert.Equal(3, library.Loans.Count(l => l.IsActive));
    }

    [Fact(DisplayName = "3. Lend: muddati o‘tgan ijarasi bor a’zoga kitob berilmaydi")]
    public void OverdueMemberCannotBorrow()
    {
        var clock = new FixedClock(Sample.Now);
        var library = Sample.Library(clock);
        library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);

        clock.AdvanceDays(15);
        Assert.Throws<LoanNotAllowedException>(() => library.Lend(Sample.Ddia.Isbn, Sample.Aziza.Id));

        library.Lend(Sample.Ddia.Isbn, Sample.Bobur.Id); // boshqa a’zoga mumkin
        library.Return(Sample.Ddd.Isbn);
        library.Lend(Sample.Refactoring.Isbn, Sample.Aziza.Id); // qarz yopildi
    }

    [Fact(DisplayName = "3. Lend: tekshiruvlar tartibi — avval kitob, keyin a’zo")]
    public void ValidationOrder()
    {
        var library = Sample.Library();
        Assert.Throws<BookNotFoundException>(() => library.Lend("yo‘q", 99));
    }

    [Fact(DisplayName = "3. Return: yangi nusxa, eski ijara o‘zgarmaydi")]
    public void ReturnReplacesLoan()
    {
        var clock = new FixedClock(Sample.Now);
        var library = Sample.Library(clock);
        var lent = library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);

        clock.AdvanceDays(5);
        var returned = library.Return(Sample.Ddd.Isbn);

        Assert.Null(lent.ReturnedOn);
        Assert.Equal(lent with { ReturnedOn = Sample.Today.AddDays(5) }, returned);
        Assert.Equal([returned], library.Loans);
    }

    [Fact(DisplayName = "3. Return: ijarada bo‘lmagan kitob")]
    public void ReturnRequiresActiveLoan()
    {
        var library = Sample.Library();
        Assert.Throws<NotOnLoanException>(() => library.Return(Sample.Ddd.Isbn));

        library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);
        library.Return(Sample.Ddd.Isbn);
        Assert.Throws<NotOnLoanException>(() => library.Return(Sample.Ddd.Isbn));
    }

    [Fact(DisplayName = "3. Qaytarilgan kitobni yana berish mumkin")]
    public void ReturnedBookCanBeLentAgain()
    {
        var library = Sample.Library();
        library.Lend(Sample.Ddd.Isbn, Sample.Aziza.Id);
        library.Return(Sample.Ddd.Isbn);
        library.Lend(Sample.Ddd.Isbn, Sample.Bobur.Id);

        Assert.Equal(2, library.Loans.Count);
        Assert.Equal(Sample.Bobur.Id, library.Loans.Single(l => l.IsActive).MemberId);
    }
}

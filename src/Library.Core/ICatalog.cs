namespace Library.Core;

/// <summary>
/// Tashqi katalog, masalan milliy kutubxonaning HTTP API’si. Tarmoq sekin
/// bo‘lishi mumkin, shuning uchun metod asinxron va bekor qilishni qo‘llaydi.
/// </summary>
public interface ICatalog
{
    /// <summary>Kitobni ISBN bo‘yicha qidiradi; topilmasa null.</summary>
    Task<Book?> FindAsync(string isbn, CancellationToken cancellationToken = default);
}

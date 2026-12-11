# Kutubxona hisobi: C# laboratoriyasi

Enji’dagi "C# TypeScript dasturchisi uchun" modulining amaliy qismi. Kitoblar, a’zolar va ijaralarni boshqaradigan kichik domen yozasiz: record’lar, nullable tiplar, LINQ, async va xatolar.

Topshiriq to‘liq holda Enji’dagi laboratoriya sahifasida. Qisqacha:

1. `src/Library.Core` ichidagi `TODO` metodlarni yozing (`Models.cs`, `LibraryService.cs`).
2. Testlar spetsifikatsiya vazifasini bajaradi: `tests/Library.Tests`. Ularni o‘zgartirmang.
3. Push qiling. GitHub Actions `build` va `test` tekshiruvlarini ishga tushiradi; natija Enji sahifasida ko‘rinadi.

Ikkala tekshiruv yashil bo‘lsa, modulning amaliy qismi o‘tilgan hisoblanadi.

## Lokal ishga tushirish

.NET 10 SDK kerak (`dotnet --version`).

```bash
dotnet build                 # ogohlantirishlar ham xato (Directory.Build.props)
dotnet test                  # hamma testlar
dotnet test --filter "DisplayName~3."   # faqat 3-qadam testlari
dotnet run --project src/Library.App    # hamma qadamlar yozilgach namoyish
```

Boshida build yashil, testlarning deyarli hammasi qizil: metodlar `NotImplementedException` tashlaydi. Qadamlarni tartib bilan yozing; har qadam testlari nomidagi raqam bilan boshlanadi.

## Qoidalar

- `tests/` va `.github/workflows/` ni o‘zgartirmang.
- Tashqi NuGet paket qo‘shmang: hammasi standart kutubxonada bor.
- Nullable ogohlantirishlarini `!` bilan bostirmang; tipni to‘g‘ri yozing.

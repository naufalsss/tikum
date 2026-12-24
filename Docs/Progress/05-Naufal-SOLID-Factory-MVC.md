# Progres Fase 2: SOLID, Factory, dan MVC (Naufal)

Bab 7 (Design Pattern dan Refactoring) dan Bab 8 (Struktur Dasar ASP.NET Core MVC).

## Potongan kode

| Bagian | File | Yang di-screenshot |
|---|---|---|
| SRP | `Core/Helpers/InputHelper.cs`, `Core/Services/PencetakLaporanKonsol.cs` | input dan cetak dipisah ke class sendiri |
| Factory Pattern | `Core/Factories/AktivitasFactory.cs`, `EndingFactory.cs` | method `Buat` |
| OCP | `Core/Interfaces/IPencetakLaporan.cs`, `Core/Models/Endings/*` | interface dan class turunan `Ending` |
| Controller | `Web/Controllers/KarakterController.cs` | `Index()` |
| View dan layout | `Web/Views/Karakter/Index.cshtml`, `Web/Views/Shared/_Layout.cshtml` | tabel Razor dan menu Karakter |

## Output

1. `dotnet run --project GaraGaraMaxWin.Demo`, blok Demo 6 (coba `4` lalu Enter untuk Good Ending, `3` lalu Enter untuk Bad Ending).
2. `dotnet run --project GaraGaraMaxWin.Web`, screenshot halaman Beranda dan Karakter.

## Penjelasan singkat

Setiap tugas dipegang satu class: `InputHelper` membaca input, `AktivitasFactory` membuat aktivitas, `EndingFactory` menentukan ending, dan `PencetakLaporanKonsol` menampilkan hasil (SRP). Aktivitas, ending, atau format cetak baru ditambahkan sebagai class baru (OCP). Good Ending tercapai jika kepercayaan istri minimal 60 dan saldo masih ada. Di web, `KarakterController` mengirim data class Core ke View Razor, dengan `_Layout.cshtml` sebagai kerangka semua halaman.

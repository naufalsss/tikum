using System.ComponentModel.DataAnnotations;
using System.Globalization;
using GaraGaraMaxWin.Core.Interfaces;
using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.Services;
using GaraGaraMaxWin.Core.ViewModels;

namespace GaraGaraMaxWin.Demo.Peragaan;

/// <summary>PEMILIK: Ridho | Peragaan Bab 10: CRUD dan validasi skenario dialog.</summary>
public static class Demo5CrudValidasi
{
    public static void Jalankan()
    {
        Console.WriteLine();
        Console.WriteLine("=== Demo 5: CRUD dan Validasi Skenario (Ridho) ===");

        // Variabelnya bertipe interface, jadi nanti cukup mengganti "new SkenarioMemori()" dengan versi EF Core.
        ISkenarioRepository repo = new SkenarioMemori();

        Console.WriteLine("\n-- Create (dengan validasi) --");
        Simpan(repo, new SkenarioDialogViewModel
        {
            Judul = "Tergoda MaxWin", KodeKarakter = "HND", Dialog = "Sekali lagi saja, pasti MaxWin!",
            DampakSaldo = -300_000, DampakStres = 10, DampakKepercayaan = -15
        });
        Simpan(repo, new SkenarioDialogViewModel
        {
            Judul = "Kiriman dari Bu Rahma", KodeKarakter = "RHM", Dialog = "Mas, uang ini untuk pesantren Fajar ya.",
            DampakSaldo = 1_500_000
        });
        Simpan(repo, new SkenarioDialogViewModel { Judul = "Abc", KodeKarakter = "XXX", DampakStres = 500 });

        Console.WriteLine("\n-- Read --");
        Tampilkan(repo);

        Console.WriteLine("\n-- Update --");
        SkenarioDialogViewModel form = SkenarioDialogViewModel.DariEntity(repo.Cari(1)!);
        form.Judul = "Hendra menolak judol";
        form.Dialog = "Cukup. Besok aku cari kerja.";
        form.DampakSaldo = 0;
        form.DampakStres = -5;
        form.DampakKepercayaan = 10;
        Console.WriteLine($"Ubah Id 1: {repo.Ubah(form.KeEntity(1))}");
        Console.WriteLine($"Ubah Id 99: {repo.Ubah(form.KeEntity(99))}");
        Tampilkan(repo);

        Console.WriteLine("\n-- Delete --");
        Console.WriteLine($"Hapus Id 2: {repo.Hapus(2)}");
        Console.WriteLine($"Hapus Id 2 lagi: {repo.Hapus(2)}");
        Tampilkan(repo);
    }

    // Di web, pengecekan ini dilakukan otomatis oleh MVC dan hasilnya dibaca lewat ModelState.IsValid.
    private static void Simpan(ISkenarioRepository repo, SkenarioDialogViewModel form)
    {
        var kesalahan = new List<ValidationResult>();
        if (Validator.TryValidateObject(form, new ValidationContext(form), kesalahan, validateAllProperties: true))
        {
            SkenarioDialog skenario = form.KeEntity();
            repo.Tambah(skenario);
            Console.WriteLine($"\"{skenario.Judul}\" disimpan dengan Id {skenario.Id}");
            return;
        }

        Console.WriteLine($"\"{form.Judul}\" ditolak:");
        foreach (ValidationResult k in kesalahan)
        {
            Console.WriteLine($"  - {k.ErrorMessage}");
        }
    }

    private static void Tampilkan(ISkenarioRepository repo)
    {
        foreach (SkenarioDialog s in repo.AmbilSemua())
        {
            string saldo = s.DampakSaldo.ToString("N0", new CultureInfo("id-ID"));
            Console.WriteLine($"[{s.Id}] {s.KodeKarakter} | {s.Judul} | saldo {saldo} | stres {s.DampakStres} | kepercayaan {s.DampakKepercayaan}");
        }
    }
}

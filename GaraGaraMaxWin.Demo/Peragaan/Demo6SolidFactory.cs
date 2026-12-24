using GaraGaraMaxWin.Core.Factories;
using GaraGaraMaxWin.Core.Helpers;
using GaraGaraMaxWin.Core.Interfaces;
using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.Models.Aktivitas;
using GaraGaraMaxWin.Core.Services;

namespace GaraGaraMaxWin.Demo.Peragaan;

/// <summary>PEMILIK: Naufal | Peragaan Bab 7: SRP, OCP, dan Factory Pattern.</summary>
public static class Demo6SolidFactory
{
    public static void Jalankan()
    {
        Console.WriteLine();
        Console.WriteLine("=== Demo 6: SOLID dan Factory Pattern (Naufal) ===");

        var status = new StatusKeluarga();
        var dompet = new DompetKeluarga(1_000_000);

        Console.WriteLine("Pilih aktivitas Pak Hendra hari ini:");
        for (int i = 0; i < AktivitasFactory.Pilihan.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {AktivitasFactory.Pilihan[i]}");
        }

        // Input, pembuatan objek, efek, dan pencetakan ditangani class yang berbeda (SRP).
        while (InputHelper.AmbilPilihan(AktivitasFactory.Pilihan.Count) is int nomor)
        {
            AktivitasHarian aktivitas = AktivitasFactory.Buat(AktivitasFactory.Pilihan[nomor - 1]);
            aktivitas.CetakInfo();
            aktivitas.JalankanEfek(status, dompet);
            Console.WriteLine($"  -> saldo {dompet.Saldo} | stres {status.TingkatStres} | kepercayaan {status.KepercayaanIstri}");
        }

        IPencetakLaporan pencetak = new PencetakLaporanKonsol();
        pencetak.Cetak(status, dompet, EndingFactory.Buat(status, dompet));
    }
}

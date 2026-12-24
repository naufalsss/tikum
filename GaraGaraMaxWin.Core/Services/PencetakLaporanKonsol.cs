using System.Globalization;
using GaraGaraMaxWin.Core.Interfaces;
using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.Models.Endings;

namespace GaraGaraMaxWin.Core.Services;

/// <summary>PEMILIK: Naufal | Bab 7 (SRP). Hanya mengurus tampilan laporan akhir di console.</summary>
public class PencetakLaporanKonsol : IPencetakLaporan
{
    public void Cetak(StatusKeluarga status, DompetKeluarga dompet, Ending ending)
    {
        Console.WriteLine("==== LAPORAN AKHIR ====");
        Console.WriteLine($"Saldo        : Rp {dompet.Saldo.ToString("N0", new CultureInfo("id-ID"))}");
        Console.WriteLine($"Stres        : {status.TingkatStres}");
        Console.WriteLine($"Kepercayaan  : {status.KepercayaanIstri}");
        Console.WriteLine($"Hasil        : {ending.Judul}");
        Console.WriteLine(ending.Cerita);
        Console.WriteLine("=======================");
    }
}

using GaraGaraMaxWin.Core.Interfaces;

namespace GaraGaraMaxWin.Core.Models.Aktivitas;

/// <summary>
/// PEMILIK: Ridho | Bab 4 (Interface lintas class).
/// Menjalankan aktivitas dalam satu hari dan menjumlahkan konflik yang dipicunya.
/// Bukan turunan AktivitasHarian, tapi sama-sama bisa dinilai lewat IDapatDievaluasi.
/// </summary>
public class LaporanHarian : IDapatDievaluasi
{
    public int Hari { get; }

    // Skala 0 sampai 100, hanya bisa diubah dari dalam class ini.
    public int SkorKonflik { get; private set; }

    public LaporanHarian(int hari)
    {
        Hari = hari;
    }

    public void Jalankan(AktivitasHarian aktivitas, StatusKeluarga status, DompetKeluarga dompet)
    {
        // Abstract method: yang berjalan adalah versi override milik tiap aktivitas.
        aktivitas.JalankanEfek(status, dompet);

        // Interface: hanya aktivitas yang memicu konflik yang menambah skor.
        if (aktivitas is IMemicuKonflik pemicu)
        {
            SkorKonflik = Math.Min(SkorKonflik + pemicu.HitungDampakKonflik(), 100);
        }
    }

    // Implementasi IDapatDievaluasi.
    public string Evaluasi()
    {
        if (SkorKonflik >= 70) return "Pertengkaran besar, keluarga terancam pecah.";
        if (SkorKonflik > 0) return "Ada ketegangan di rumah.";
        return "Hari yang tenang tanpa konflik.";
    }
}

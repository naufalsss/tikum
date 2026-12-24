using GaraGaraMaxWin.Core.Models.Aktivitas;

namespace GaraGaraMaxWin.Core.Factories;

/// <summary>
/// PEMILIK: Naufal | Bab 7 (Factory Pattern dan OCP).
/// Membuat objek aktivitas dari kode teks. Aktivitas baru cukup ditambah satu baris di daftar.
/// </summary>
public static class AktivitasFactory
{
    private static readonly Dictionary<string, Func<AktivitasHarian>> _daftar = new()
    {
        ["memancing"] = () => new AktivitasMemancing(),
        ["merokok"] = () => new AktivitasMerokok(),
        ["judol"] = () => new AktivitasJudol(),
        ["bekerja"] = () => new AktivitasBekerja(),
    };

    public static IReadOnlyList<string> Pilihan { get; } = _daftar.Keys.ToList();

    public static AktivitasHarian Buat(string kode) =>
        _daftar.TryGetValue(kode, out Func<AktivitasHarian>? buat)
            ? buat()
            : throw new ArgumentException($"Aktivitas tidak dikenal: {kode}", nameof(kode));
}

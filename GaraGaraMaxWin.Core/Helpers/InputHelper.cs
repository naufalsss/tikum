namespace GaraGaraMaxWin.Core.Helpers;

/// <summary>
/// PEMILIK: Naufal | Bab 7 (SRP). Hanya mengurus membaca dan memvalidasi input pemain.
/// </summary>
public static class InputHelper
{
    // Mengembalikan angka 1..maks, atau null jika pemain menekan Enter kosong atau input habis.
    public static int? AmbilPilihan(int maks)
    {
        while (true)
        {
            Console.Write($"Pilih 1-{maks} (Enter untuk selesai): ");
            string? teks = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(teks)) return null;
            if (int.TryParse(teks, out int angka) && angka >= 1 && angka <= maks) return angka;
            Console.WriteLine($"Masukkan angka 1 sampai {maks}.");
        }
    }
}

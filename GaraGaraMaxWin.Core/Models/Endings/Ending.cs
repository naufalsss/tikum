namespace GaraGaraMaxWin.Core.Models.Endings;

/// <summary>
/// PEMILIK: Naufal | Bab 7 (OCP).
/// Kerangka semua ending. Menambah ending baru cukup membuat turunan baru tanpa mengubah yang lama.
/// </summary>
public abstract class Ending
{
    public abstract string Judul { get; }
    public abstract string Cerita { get; }
}

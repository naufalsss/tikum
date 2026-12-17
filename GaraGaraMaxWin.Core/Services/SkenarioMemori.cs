using GaraGaraMaxWin.Core.Interfaces;
using GaraGaraMaxWin.Core.Models;

namespace GaraGaraMaxWin.Core.Services;

/// <summary>
/// PEMILIK: Ridho | Bab 10 (CRUD), memakai List&lt;T&gt; dan lambda dari Bab 5. Penyimpanan sementara di memori.
/// </summary>
// shortcut: data hilang saat aplikasi ditutup dan tidak aman untuk banyak pengguna sekaligus, ganti dengan versi EF Core (Bab 9).
public class SkenarioMemori : ISkenarioRepository
{
    private readonly List<SkenarioDialog> _daftar = new();
    private int _idBerikutnya = 1;

    public IReadOnlyList<SkenarioDialog> AmbilSemua() => _daftar;

    public SkenarioDialog? Cari(int id) => _daftar.Find(s => s.Id == id);

    public void Tambah(SkenarioDialog skenario)
    {
        skenario.Id = _idBerikutnya++;
        _daftar.Add(skenario);
    }

    public bool Ubah(SkenarioDialog skenario)
    {
        int posisi = _daftar.FindIndex(s => s.Id == skenario.Id);
        if (posisi < 0) return false;

        _daftar[posisi] = skenario;
        return true;
    }

    public bool Hapus(int id) => _daftar.RemoveAll(s => s.Id == id) > 0;
}

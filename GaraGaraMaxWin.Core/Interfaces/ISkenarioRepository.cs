using GaraGaraMaxWin.Core.Models;

namespace GaraGaraMaxWin.Core.Interfaces;

/// <summary>
/// PEMILIK: Ridho | Bab 10 (CRUD), memakai konsep interface Bab 4.
/// Kontrak penyimpanan skenario. Controller hanya mengenal interface ini,
/// jadi versi memori bisa diganti versi EF Core (Bab 9, Aris) tanpa mengubah controller.
/// </summary>
public interface ISkenarioRepository
{
    IReadOnlyList<SkenarioDialog> AmbilSemua();

    // null kalau Id tidak ada.
    SkenarioDialog? Cari(int id);

    // Mengisi Id skenario yang baru.
    void Tambah(SkenarioDialog skenario);

    // false kalau Id tidak ada.
    bool Ubah(SkenarioDialog skenario);
    bool Hapus(int id);
}

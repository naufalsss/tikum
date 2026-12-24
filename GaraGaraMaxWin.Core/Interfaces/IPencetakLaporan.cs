using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.Models.Endings;

namespace GaraGaraMaxWin.Core.Interfaces;

/// <summary>
/// PEMILIK: Naufal | Bab 7 (OCP). Format cetak lain (file, JSON) cukup dibuat sebagai implementasi baru.
/// </summary>
public interface IPencetakLaporan
{
    void Cetak(StatusKeluarga status, DompetKeluarga dompet, Ending ending);
}

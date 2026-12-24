using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.Models.Endings;

namespace GaraGaraMaxWin.Core.Factories;

/// <summary>
/// PEMILIK: Naufal | Bab 7 (Factory Pattern).
/// Satu-satunya tempat yang menentukan ending mana yang dibuat.
/// </summary>
public static class EndingFactory
{
    public const int BatasKepercayaan = 60;

    public static Ending Buat(StatusKeluarga status, DompetKeluarga dompet) =>
        status.KepercayaanIstri >= BatasKepercayaan && dompet.AdaUang
            ? new GoodEnding()
            : new BadEnding();
}

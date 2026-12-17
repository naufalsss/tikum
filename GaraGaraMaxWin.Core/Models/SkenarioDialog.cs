namespace GaraGaraMaxWin.Core.Models;

/// <summary>
/// PEMILIK: Ridho | Bab 10 (CRUD). Entity untuk DbSet&lt;SkenarioDialog&gt; di Bab 9 (Aris).
/// Satu adegan dialog beserta dampaknya pada keluarga. Aturan validasi form ada di SkenarioDialogViewModel.
/// </summary>
public class SkenarioDialog
{
    // Diisi oleh penyimpanan, bukan oleh admin.
    public int Id { get; set; }
    public string Judul { get; set; } = "";

    // Kode tokoh yang berbicara: "HND", "RHM", atau "FJR" (sama dengan Karakter.Kode).
    public string KodeKarakter { get; set; } = "";
    public string Dialog { get; set; } = "";

    // Dampak terhadap DompetKeluarga dan StatusKeluarga, boleh negatif.
    public int DampakSaldo { get; set; }
    public int DampakStres { get; set; }
    public int DampakKepercayaan { get; set; }
}

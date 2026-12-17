using System.ComponentModel.DataAnnotations;
using GaraGaraMaxWin.Core.Models;

namespace GaraGaraMaxWin.Core.ViewModels;

/// <summary>
/// PEMILIK: Ridho | Bab 10 (ViewModel dan DataAnnotations).
/// Bentuk data khusus form. Dipisah dari entity supaya aturan form tidak bercampur dengan tabel database,
/// dan Id tidak bisa diubah lewat form.
/// </summary>
public class SkenarioDialogViewModel
{
    [Display(Name = "Judul skenario")]
    [Required(ErrorMessage = "Judul wajib diisi.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Judul harus 5 sampai 100 karakter.")]
    public string Judul { get; set; } = "";

    [Display(Name = "Tokoh")]
    [Required(ErrorMessage = "Pilih salah satu tokoh.")]
    [RegularExpression("HND|RHM|FJR", ErrorMessage = "Tokoh tidak dikenal.")]
    public string KodeKarakter { get; set; } = "";

    [Display(Name = "Isi dialog")]
    [Required(ErrorMessage = "Isi dialog wajib diisi.")]
    [StringLength(500, ErrorMessage = "Isi dialog maksimal 500 karakter.")]
    public string Dialog { get; set; } = "";

    // Bertipe int? supaya kolom yang dikosongkan ditangkap [Required] dengan pesan bahasa Indonesia.
    [Display(Name = "Dampak saldo (Rp)")]
    [Required(ErrorMessage = "Dampak saldo wajib diisi.")]
    [Range(-10_000_000, 10_000_000, ErrorMessage = "Dampak saldo harus -10.000.000 sampai 10.000.000.")]
    public int? DampakSaldo { get; set; } = 0;

    [Display(Name = "Dampak stres")]
    [Required(ErrorMessage = "Dampak stres wajib diisi.")]
    [Range(-100, 100, ErrorMessage = "Dampak stres harus -100 sampai 100.")]
    public int? DampakStres { get; set; } = 0;

    [Display(Name = "Dampak kepercayaan istri")]
    [Required(ErrorMessage = "Dampak kepercayaan wajib diisi.")]
    [Range(-100, 100, ErrorMessage = "Dampak kepercayaan harus -100 sampai 100.")]
    public int? DampakKepercayaan { get; set; } = 0;

    public static SkenarioDialogViewModel DariEntity(SkenarioDialog s) => new()
    {
        Judul = s.Judul,
        KodeKarakter = s.KodeKarakter,
        Dialog = s.Dialog,
        DampakSaldo = s.DampakSaldo,
        DampakStres = s.DampakStres,
        DampakKepercayaan = s.DampakKepercayaan
    };

    // Dipanggil setelah validasi lolos, jadi semua angka pasti terisi.
    public SkenarioDialog KeEntity(int id = 0) => new()
    {
        Id = id,
        Judul = Judul,
        KodeKarakter = KodeKarakter,
        Dialog = Dialog,
        DampakSaldo = DampakSaldo!.Value,
        DampakStres = DampakStres!.Value,
        DampakKepercayaan = DampakKepercayaan!.Value
    };
}

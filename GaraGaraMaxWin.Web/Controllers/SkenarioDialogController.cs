using GaraGaraMaxWin.Core.Interfaces;
using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GaraGaraMaxWin.Web.Controllers;

/// <summary>PEMILIK: Ridho | Bab 10 (CRUD dan validasi form). Panel admin untuk skenario dialog game.</summary>
[AutoValidateAntiforgeryToken]
public class SkenarioDialogController : Controller
{
    private readonly ISkenarioRepository _repo;

    public SkenarioDialogController(ISkenarioRepository repo)
    {
        _repo = repo;
    }

    // Read
    public IActionResult Index() => View(_repo.AmbilSemua());

    // Create
    public IActionResult Create() => View(new SkenarioDialogViewModel());

    [HttpPost]
    public IActionResult Create(SkenarioDialogViewModel form)
    {
        // Validasi di server tetap wajib karena validasi di browser bisa dimatikan.
        if (!ModelState.IsValid) return View(form);

        _repo.Tambah(form.KeEntity());
        TempData["Pesan"] = $"Skenario \"{form.Judul}\" disimpan.";
        return RedirectToAction(nameof(Index));
    }

    // Update
    public IActionResult Edit(int id)
    {
        SkenarioDialog? skenario = _repo.Cari(id);
        return skenario == null ? NotFound() : View(SkenarioDialogViewModel.DariEntity(skenario));
    }

    [HttpPost]
    public IActionResult Edit(int id, SkenarioDialogViewModel form)
    {
        if (!ModelState.IsValid) return View(form);
        if (!_repo.Ubah(form.KeEntity(id))) return NotFound();

        TempData["Pesan"] = $"Skenario \"{form.Judul}\" diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    // Delete: GET hanya menampilkan konfirmasi, data baru dihapus lewat POST.
    public IActionResult Delete(int id)
    {
        SkenarioDialog? skenario = _repo.Cari(id);
        return skenario == null ? NotFound() : View(skenario);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        if (!_repo.Hapus(id)) return NotFound();

        TempData["Pesan"] = "Skenario dihapus.";
        return RedirectToAction(nameof(Index));
    }
}

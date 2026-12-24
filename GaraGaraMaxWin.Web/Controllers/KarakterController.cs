using GaraGaraMaxWin.Core.Models;
using GaraGaraMaxWin.Core.Models.Karakters;
using Microsoft.AspNetCore.Mvc;

namespace GaraGaraMaxWin.Web.Controllers;

/// <summary>PEMILIK: Naufal | Bab 8 (Controller).</summary>
public class KarakterController : Controller
{
    // Model diambil dari class Core, lalu dikirim ke View.
    public IActionResult Index() => View(new Karakter[] { new PakHendra(), new BuRahma(), new Fajar() });
}

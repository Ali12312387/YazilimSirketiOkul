using Microsoft.AspNetCore.Mvc;
using takvim.Models;
using takvim.Services;

namespace takvim.Controllers
{
    public class EtkinlikController : Controller
    {
        private readonly IEtkinlikService _etkinlikService;
        private readonly ILogger<EtkinlikController> _logger;

        public EtkinlikController(IEtkinlikService etkinlikService, ILogger<EtkinlikController> logger)
        {
            _etkinlikService = etkinlikService;
            _logger = logger;
        }

        public IActionResult Index(DateTime? baslangicTarihi, DateTime? bitisTarihi, string? kategori, string? aramaMetni)
        {
            var model = new EtkinlikFilterViewModel
            {
                BaslangicTarihi = baslangicTarihi,
                BitisTarihi = bitisTarihi,
                Kategori = kategori,
                AramaMetni = aramaMetni,
                Kategoriler = _etkinlikService.KategorileriGetir()
            };

            if (baslangicTarihi.HasValue || bitisTarihi.HasValue || !string.IsNullOrWhiteSpace(kategori) || !string.IsNullOrWhiteSpace(aramaMetni))
            {
                model.Etkinlikler = _etkinlikService.EtkinlikFiltrele(baslangicTarihi, bitisTarihi, kategori, aramaMetni);
            }
            else
            {
                model.Etkinlikler = _etkinlikService.TumEtkinlikleriGetir();
            }

            return View(model);
        }

        public IActionResult Detay(int id)
        {
            var etkinlik = _etkinlikService.EtkinlikGetir(id);
            
            if (etkinlik == null)
            {
                return NotFound();
            }

            return View(etkinlik);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using takvim.Models;
using takvim.Services;

namespace takvim.Controllers
{
    public class AdminController : Controller
    {
        private readonly IEtkinlikService _etkinlikService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IEtkinlikService etkinlikService, ILogger<AdminController> logger)
        {
            _etkinlikService = etkinlikService;
            _logger = logger;
        }

        // Admin Panel Ana Sayfa
        public IActionResult Index()
        {
            var etkinlikler = _etkinlikService.TumEtkinlikleriGetir();
            return View(etkinlikler);
        }

        // Yeni Etkinlik Ekleme Formu
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // Yeni Etkinlik Ekleme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(Etkinlik etkinlik)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _etkinlikService.EtkinlikEkle(etkinlik);
                    TempData["SuccessMessage"] = "Etkinlik başarıyla eklendi!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Etkinlik eklenirken hata oluştu");
                    ModelState.AddModelError("", "Etkinlik eklenirken bir hata oluştu.");
                }
            }
            return View(etkinlik);
        }

        // Etkinlik Düzenleme Formu
        [HttpGet]
        public IActionResult Duzenle(int id)
        {
            var etkinlik = _etkinlikService.EtkinlikGetir(id);
            if (etkinlik == null)
            {
                return NotFound();
            }
            return View(etkinlik);
        }

        // Etkinlik Düzenleme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(Etkinlik etkinlik)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _etkinlikService.EtkinlikGuncelle(etkinlik);
                    TempData["SuccessMessage"] = "Etkinlik başarıyla güncellendi!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Etkinlik güncellenirken hata oluştu");
                    ModelState.AddModelError("", "Etkinlik güncellenirken bir hata oluştu.");
                }
            }
            return View(etkinlik);
        }

        // Etkinlik Silme (Soft Delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            try
            {
                _etkinlikService.EtkinlikSil(id);
                TempData["SuccessMessage"] = "Etkinlik başarıyla silindi!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik silinirken hata oluştu");
                TempData["ErrorMessage"] = "Etkinlik silinirken bir hata oluştu.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Etkinlik Kalıcı Silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaliciSil(int id)
        {
            try
            {
                _etkinlikService.EtkinlikKaliciSil(id);
                TempData["SuccessMessage"] = "Etkinlik kalıcı olarak silindi!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik kalıcı silinirken hata oluştu");
                TempData["ErrorMessage"] = "Etkinlik silinirken bir hata oluştu.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

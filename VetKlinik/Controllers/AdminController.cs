using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Guvenlik;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    // Yönetim paneli: özet, LINQ istatistikleri, onay bekleyenler, hizmet raporu, kullanıcılar
    [Authorize(Roles = Roller.Admin)]
    public class AdminController : Controller
    {
        private readonly IRaporServisi _rapor;
        private readonly IRandevuServisi _randevular;

        public AdminController(IRaporServisi rapor, IRandevuServisi randevular)
        {
            _rapor = rapor;
            _randevular = randevular;
        }

        // GET /Admin?baslangic=2026-11-01&bitis=2026-11-30
        public async Task<IActionResult> Index(DateOnly? baslangic, DateOnly? bitis)
        {
            ViewData["Title"] = "Yönetim Paneli";
            var vm = new AdminPanelVM
            {
                Ozet = await _rapor.PanelOzetiAsync(),
                Istatistik = await _rapor.IstatistikAsync(),
                Rapor = await _rapor.HizmetRaporuAsync(baslangic, bitis),
                Bekleyenler = (await _randevular.ListeleAsync(User.AktifKullaniciAl(), RandevuDurumu.Bekliyor))
                    .OrderBy(r => r.Baslangic)
                    .ToList(),
                Baslangic = baslangic,
                Bitis = bitis
            };
            return View(vm);
        }

        // HAFTA 11 — N+1 önlenmiş kullanıcı listesi (döngüde GetRolesAsync çağrılmaz)
        public async Task<IActionResult> Kullanicilar()
        {
            ViewData["Title"] = "Kullanıcılar";
            var kullanicilar = await _rapor.KullanicilariListeleAsync();
            var vm = kullanicilar.Select(k => new KullaniciSatiriVM
            {
                Id = k.Id,
                AdSoyad = k.AdSoyad,
                Email = k.Email,
                Roller = k.Roller,
                ApiAnahtariVar = k.ApiAnahtariVar
            }).ToList();
            return View(vm);
        }
    }
}

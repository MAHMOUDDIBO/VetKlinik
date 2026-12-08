using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Guvenlik;
using VetKlinik.Models;

namespace VetKlinik.ViewComponents;

/// <summary>
/// HAFTA 3 &amp; HAFTA 11 — View Component: veriyi KENDİ getirir.
/// Layout'ta durur; hiçbir controller bekleyen randevu sayısını ViewData'ya koymak zorunda kalmaz.
/// Sorgu veritabanında COUNT(*) olarak çalışır; satırlar belleğe gelmez.
/// </summary>
public class BekleyenRandevuRozetiViewComponent : ViewComponent
{
    private readonly UygulamaDbContext _db;

    public BekleyenRandevuRozetiViewComponent(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
            return View(0);

        var k = UserClaimsPrincipal.AktifKullaniciAl();
        var sorgu = _db.Randevular.Where(r => r.Durum == RandevuDurumu.Bekliyor);

        if (k.VeterinerMi && !k.AdminMi)
            sorgu = sorgu.Where(r => r.VeterinerId == k.VeterinerId);
        else if (!k.AdminMi)
            sorgu = sorgu.Where(r => r.EvcilHayvan.SahipId == k.Id);

        var adet = await sorgu.CountAsync();
        return View(adet);
    }
}

using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Guvenlik;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    public class RaporServisi : IRaporServisi
    {
        private readonly UygulamaDbContext _db;

        public RaporServisi(UygulamaDbContext db)
        {
            _db = db;
        }

        // Hizmet türüne göre randevu sayısı ve ciro.
        // Filtre veritabanında (Where), gruplama bellekte: SQLite decimal toplamayı (SUM) desteklemez.
        public async Task<List<HizmetRaporSatiri>> HizmetRaporuAsync(DateOnly? baslangic, DateOnly? bitis)
        {
            var sorgu = _db.Randevular.AsNoTracking()
                .Where(r => r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi);

            if (baslangic is not null)
            {
                var bas = baslangic.Value.ToDateTime(TimeOnly.MinValue);
                sorgu = sorgu.Where(r => r.Baslangic >= bas);
            }
            if (bitis is not null)
            {
                var bit = bitis.Value.ToDateTime(TimeOnly.MinValue).AddDays(1);
                sorgu = sorgu.Where(r => r.Baslangic < bit);
            }

            var satirlar = await sorgu
                .Select(r => new { r.Hizmet.HizmetAdi, r.Durum, r.Ucret })
                .ToListAsync();

            return satirlar
                .GroupBy(s => s.HizmetAdi)
                .Select(g => new HizmetRaporSatiri(
                    g.Key,
                    g.Count(),
                    g.Count(s => s.Durum == RandevuDurumu.Tamamlandi),
                    g.Where(s => s.Durum == RandevuDurumu.Tamamlandi).Sum(s => s.Ucret)))
                .OrderByDescending(s => s.Ciro)
                .ThenBy(s => s.HizmetAdi)
                .ToList();
        }

        public async Task<PanelOzeti> PanelOzetiAsync()
        {
            var bugun = DateTime.Today;
            var yarin = bugun.AddDays(1);

            var uyeRolId = await _db.Roles.Where(r => r.Name == Roller.Uye).Select(r => r.Id).FirstOrDefaultAsync();

            return new PanelOzeti(
                await _db.Hizmetler.CountAsync(),
                await _db.Veterinerler.CountAsync(),
                await _db.UserRoles.CountAsync(ur => ur.RoleId == uyeRolId),
                await _db.EvcilHayvanlar.CountAsync(),
                await _db.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Bekliyor),
                await _db.Randevular.CountAsync(r => r.Baslangic >= bugun && r.Baslangic < yarin &&
                                                     r.Durum != RandevuDurumu.Reddedildi &&
                                                     r.Durum != RandevuDurumu.IptalEdildi));
        }

        // HAFTA 9 & HAFTA 11 — LINQ istatistikleri ve GroupBy.
        // Sayım (CountAsync), varlık kontrolü (AnyAsync) ve tür dağılımı (GroupBy + Count) doğrudan SQL'de çalışır.
        // Decimal toplama/ortalama/min/max ise yalnızca gereken sütunlar (Select) çekilip bellekte hesaplanır
        // çünkü SQLite decimal üzerinde AVG/SUM/MIN/MAX desteklemez.
        public async Task<KlinikIstatistik> IstatistikAsync()
        {
            var ucretler = await _db.Hizmetler.AsNoTracking()
                .Select(h => h.Ucret)
                .ToListAsync();

            decimal ortUcret = ucretler.Count > 0 ? ucretler.Average() : 0;
            decimal minUcret = ucretler.Count > 0 ? ucretler.Min() : 0;
            decimal maxUcret = ucretler.Count > 0 ? ucretler.Max() : 0;
            bool pahaliVarMi = await _db.Hizmetler.AnyAsync(h => (double)h.Ucret >= 2000);

            var toplamRandevu = await _db.Randevular.CountAsync();
            var tamamlananRandevu = await _db.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Tamamlandi);

            var tamamlananUcretler = await _db.Randevular.AsNoTracking()
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                .Select(r => r.Ucret)
                .ToListAsync();
            var toplamCiro = tamamlananUcretler.Sum();

            var turDagilimi = (await _db.EvcilHayvanlar.AsNoTracking()
                .GroupBy(h => h.Tur)
                .Select(g => new { Tur = g.Key, Adet = g.Count() })
                .OrderByDescending(t => t.Adet)
                .ToListAsync())
                .Select(t => new TurDagilimiSatiri(t.Tur, t.Adet))
                .ToList();

            var randevuVerisi = await _db.Randevular.AsNoTracking()
                .Where(r => r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi)
                .Select(r => new { r.Veteriner.VeterinerAdSoyad, r.Durum, r.Ucret })
                .ToListAsync();

            var hekimRaporu = randevuVerisi
                .GroupBy(r => r.VeterinerAdSoyad)
                .Select(g => new HekimRaporSatiri(
                    g.Key,
                    g.Count(),
                    g.Count(x => x.Durum == RandevuDurumu.Tamamlandi),
                    g.Where(x => x.Durum == RandevuDurumu.Tamamlandi).Sum(x => x.Ucret)))
                .OrderByDescending(h => h.RandevuSayisi)
                .ThenBy(h => h.VeterinerAdSoyad)
                .ToList();

            return new KlinikIstatistik(
                ortUcret, minUcret, maxUcret,
                toplamRandevu, tamamlananRandevu, toplamCiro, pahaliVarMi,
                turDagilimi, hekimRaporu);
        }

        // HAFTA 11 — N+1 önleme (Hafta 11 ders notu bölüm 3.1):
        // Kullanıcılar ve rol eşleşmeleri döngü içinde ayrı ayrı değil, toplu iki sorguda alınır.
        public async Task<List<KullaniciBilgisi>> KullanicilariListeleAsync()
        {
            var kullanicilar = await _db.Users.AsNoTracking()
                .OrderBy(k => k.AdSoyad)
                .Select(k => new { k.Id, k.AdSoyad, Email = k.Email ?? "", ApiAnahtariVar = k.ApiAnahtariOzeti != null })
                .ToListAsync();

            var rolEslesmeleri = await (
                from ur in _db.UserRoles.AsNoTracking()
                join r in _db.Roles.AsNoTracking() on ur.RoleId equals r.Id
                select new { ur.UserId, Rol = r.Name ?? "" }
            ).ToListAsync();

            var rolSozlugu = rolEslesmeleri
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Rol).OrderBy(x => x).ToList());

            return kullanicilar
                .Select(k => new KullaniciBilgisi(
                    k.Id,
                    k.AdSoyad,
                    k.Email,
                    rolSozlugu.GetValueOrDefault(k.Id, []),
                    k.ApiAnahtariVar))
                .ToList();
        }
    }
}

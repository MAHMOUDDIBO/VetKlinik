using VetKlinik.Models;

namespace VetKlinik.ViewModels;

/// <summary>
/// HAFTA 9 &amp; HAFTA 11 — /Hizmet sayfasının modeli.
/// Sayı alanları (VeterinerSayisi, RandevuSayisi) EF Core navigation Count alt sorgusuyla veritabanında hesaplanır.
/// </summary>
public class HizmetListeVM
{
    public List<HizmetSatiriVM> Hizmetler { get; set; } = [];
    public string? Ara { get; set; }
    public string? Sirala { get; set; }
    public int ToplamHizmet { get; set; }
    public Hizmet? SonBakilan { get; set; }
}

public class HizmetSatiriVM
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public int VeterinerSayisi { get; set; }
    public int RandevuSayisi { get; set; }
}

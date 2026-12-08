namespace VetKlinik.Services;

/// <summary>
/// HAFTA 9 &amp; HAFTA 11 — veritabanında Skip/Take ile sayfalanmış sorguların ortak dönüş tipi.
/// </summary>
public record SayfaliSonuc<T>(List<T> Kayitlar, int ToplamKayit, int Sayfa, int ToplamSayfa);

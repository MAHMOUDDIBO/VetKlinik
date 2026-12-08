using VetKlinik.Models;

namespace VetKlinik.ViewModels;

/// <summary>
/// HAFTA 9 &amp; HAFTA 11 — /EvcilHayvan listesi ve /EvcilHayvan/Detay için güçlü tipli ViewModel'ler.
/// ViewData'ya dağıtmak yerine tek bir ViewModel kullanılır; view LINQ çalıştırmaz.
/// </summary>
public class EvcilHayvanListeVM
{
    public List<EvcilHayvan> Hayvanlar { get; set; } = [];
    public List<string> Turler { get; set; } = [];
    public string? Tur { get; set; }
    public string? Ara { get; set; }
    public string? Sirala { get; set; }
    public int Sayfa { get; set; } = 1;
    public int ToplamSayfa { get; set; } = 1;
    public int ToplamHayvan { get; set; }
    public bool UyeMi { get; set; }
}

public class EvcilHayvanDetayVM
{
    public EvcilHayvan Hayvan { get; set; } = default!;
    public List<AsiKaydi> Asilar { get; set; } = [];
    public List<AsiKaydi> YaklasanAsilar { get; set; } = [];
    public List<Randevu> Randevular { get; set; } = [];
    public bool Duzenleyebilir { get; set; }
    public bool PersonelMi { get; set; }
}

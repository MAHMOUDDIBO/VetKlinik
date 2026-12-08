using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.ViewModels;

/// <summary>
/// Ana sayfa, yönetim paneli ve kullanıcı listesi için güçlü tipli ViewModel'ler.
/// </summary>
public class AnaSayfaVM
{
    public List<Hizmet> Hizmetler { get; set; } = [];
    public List<Veteriner> Veterinerler { get; set; } = [];
}

public class AdminPanelVM
{
    public PanelOzeti Ozet { get; set; } = default!;
    public KlinikIstatistik Istatistik { get; set; } = default!;
    public List<HizmetRaporSatiri> Rapor { get; set; } = [];
    public List<Randevu> Bekleyenler { get; set; } = [];
    public DateOnly? Baslangic { get; set; }
    public DateOnly? Bitis { get; set; }
}

public class KullaniciSatiriVM
{
    public string Id { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string Email { get; set; } = "";
    public List<string> Roller { get; set; } = [];
    public bool ApiAnahtariVar { get; set; }
}

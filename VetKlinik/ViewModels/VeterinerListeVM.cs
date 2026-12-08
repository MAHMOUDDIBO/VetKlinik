using VetKlinik.Models;

namespace VetKlinik.ViewModels;

/// <summary>
/// HAFTA 9 &amp; HAFTA 11 — /Veteriner sayfasının modeli.
/// Süzgeç (HizmetId), arama (Ara) ve sıralama (Sirala) değerlerini view'a taşır.
/// </summary>
public class VeterinerListeVM
{
    public List<Veteriner> Veterinerler { get; set; } = [];
    public int? HizmetId { get; set; }
    public string? Ara { get; set; }
    public string? Sirala { get; set; }
    public int ToplamHekim { get; set; }
}

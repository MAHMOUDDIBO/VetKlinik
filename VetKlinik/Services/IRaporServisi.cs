namespace VetKlinik.Services
{
    public record HizmetRaporSatiri(string HizmetAdi, int RandevuSayisi, int TamamlananSayisi, decimal Ciro);

    public record HekimRaporSatiri(string VeterinerAdSoyad, int RandevuSayisi, int TamamlananSayisi, decimal Ciro);

    public record TurDagilimiSatiri(string Tur, int Adet);

    public record PanelOzeti(int HizmetSayisi, int HekimSayisi, int UyeSayisi, int HayvanSayisi,
        int BekleyenRandevu, int BugunkuRandevu);

    public record KlinikIstatistik(
        decimal OrtalamaHizmetUcreti,
        decimal EnUcuzHizmetUcreti,
        decimal EnPahaliHizmetUcreti,
        int ToplamRandevu,
        int TamamlananRandevu,
        decimal ToplamCiro,
        bool PahaliHizmetVarMi,
        List<TurDagilimiSatiri> TurDagilimi,
        List<HekimRaporSatiri> HekimRaporu);

    public record KullaniciBilgisi(string Id, string AdSoyad, string Email, List<string> Roller, bool ApiAnahtariVar);

    public interface IRaporServisi
    {
        Task<List<HizmetRaporSatiri>> HizmetRaporuAsync(DateOnly? baslangic, DateOnly? bitis);
        Task<PanelOzeti> PanelOzetiAsync();
        Task<KlinikIstatistik> IstatistikAsync();
        Task<List<KullaniciBilgisi>> KullanicilariListeleAsync();
    }
}

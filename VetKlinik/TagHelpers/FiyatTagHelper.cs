using Microsoft.AspNetCore.Razor.TagHelpers;

namespace VetKlinik.TagHelpers;

/// <summary>
/// HAFTA 5 — projenin KENDİ Tag Helper'ı.
/// Kullanımı:  &lt;fiyat deger="@h.Ucret" /&gt;
/// Ürettiği:   &lt;span class="fiyat"&gt;500,00 ₺&lt;/span&gt;
///
/// _ViewImports.cshtml'deki "@addTagHelper *, VetKlinik" satırı sayesinde view'larda tanınır.
/// </summary>
public class FiyatTagHelper : TagHelper
{
    public decimal Deger { get; set; }

    public string ParaBirimi { get; set; } = "₺";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;

        var mevcutSinif = output.Attributes["class"]?.Value?.ToString();
        var sinif = string.IsNullOrWhiteSpace(mevcutSinif) ? "fiyat" : $"fiyat {mevcutSinif}";
        output.Attributes.SetAttribute("class", sinif);
        output.Content.SetContent($"{Deger:N2} {ParaBirimi}");
    }
}

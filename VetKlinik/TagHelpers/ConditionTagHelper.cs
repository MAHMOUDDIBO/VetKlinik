using Microsoft.AspNetCore.Razor.TagHelpers;

namespace VetKlinik.TagHelpers;

/// <summary>
/// HAFTA 5 — ConditionTagHelper.
/// Koşul false ise etiket içeriğiyle birlikte hiç üretilmez.
/// </summary>
[HtmlTargetElement(Attributes = nameof(Condition))]
public class ConditionTagHelper : TagHelper
{
    public bool Condition { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (!Condition)
            output.SuppressOutput();
    }
}

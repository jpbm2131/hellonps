using ANPS.Site.Core.Bundlers;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ANPS.Site.Core.TagHelpers;

[HtmlTargetElement("bundle")]
public class BundleTagHelper : TagHelperBase
{
    private BundleTable BundleTable { get; }
    public string Name { get; set; }
    public TiposDeBundle Tipo { get; set; }

    public BundleTagHelper(BundleTable BundleTable)
    {
        this.BundleTable = BundleTable;
    }


    #region Overrides of TagHelperBase

    protected override void Processar(TagHelperContext Context, TagHelperOutput Output, TagAttribute[] DataAttributes)
    {
        Output.Reinitialize("", TagMode.StartTagOnly);

        if (Name == null)
        {
            Output.Content.AppendHtml("<!-- A tag Bundle precisa de um atributo 'name' definido -->");
            return;
        }

        Output.Content.SetHtmlContent(this.BundleTable.RenderBundle(Name, Tipo));


    }

    #endregion
}
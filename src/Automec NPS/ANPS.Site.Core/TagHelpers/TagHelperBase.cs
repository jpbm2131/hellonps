using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ANPS.Site.Core.TagHelpers;

public abstract class TagHelperBase : TagHelper
{
    private readonly List<TagAttribute> _Data = new();

    [HtmlAttributeName("class")]
    public string CssClass { get; set; }

    public string ID { get; set; }

    private void SetDataProps(TagHelperContext Context)
    {
        var DataProps = Context.AllAttributes.Where(x => x.Name.StartsWith("data-"));

        foreach (var Prop in DataProps)
        {
            _Data.Add(new TagAttribute(Prop.Name, Prop.Value.ToString()));
        }
    }

    protected bool CBool(object Attr)
    {
        if (Attr is null)
        {
            return false;
        }

        return Attr.ToString().ToUpper().Equals("TRUE");
    }
    public override void Process(TagHelperContext Context, TagHelperOutput Output)
    {
        SetDataProps(Context);
        this.Processar(Context, Output, _Data.ToArray());
    }
    protected abstract void Processar(TagHelperContext Context, TagHelperOutput Output, TagAttribute[] DataAttributes);
}
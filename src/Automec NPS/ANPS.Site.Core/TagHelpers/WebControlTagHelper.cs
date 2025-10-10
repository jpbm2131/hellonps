using System.Text;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.TagHelpers
{
    [HtmlTargetElement("webcontrol", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class WebControlTagHelper : TagHelperBase
    {
        public WebControl Webcontrol { get; set; }
        public WebControl[] Webcontrols { get; set; }


        protected override void Processar(TagHelperContext Context, TagHelperOutput Output, TagAttribute[] DataAttributes)
        {

            Output.Reinitialize("", TagMode.StartTagOnly);

            if (this.Webcontrol == null && this.Webcontrols is null)
            {

#if DEBUG
                Output.Content.AppendHtml("<!-- NulReference para renderizar WebControl -->");
#endif

                return;
            }

            var SB = new StringBuilder();
            if (this.Webcontrol is not null)
            {
                this.Webcontrol.CssClass = new string(this.Webcontrol.CssClass.Ou(string.Empty) + " " + this.CssClass).Trim();
                if (Context.AllAttributes["id"] is not null)
                {
                    this.Webcontrol.ID = Context.AllAttributes["id"].Value.ToString();
                }

                SB.Append(this.Webcontrol.Html.Ou(string.Empty));
            }

            if (this.Webcontrols.SafeCount() > 0)
            {
                foreach (var WebControlitem in this.Webcontrols)
                {
                    if (WebControlitem is not null)
                    {
                        WebControlitem.CssClass = this.CssClass;
                        SB.Append(WebControlitem.Html.Ou(string.Empty));
                    }

                }
            }

            Output.Content.SetHtmlContent(SB.ToString());

        }
    }
}

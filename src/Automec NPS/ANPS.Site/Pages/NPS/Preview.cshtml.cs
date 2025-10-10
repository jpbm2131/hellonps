using ANPS.Site.Core.Pages;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;

namespace ANPS.Site.Pages.NPS
{
    public class PreviewModel : AuthPage
    {
        public PreviewModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public async Task<IActionResult> OnGetAsync(string PreviewID)
        {
            var Url = API.MapEndPoint($"/v1/pesquisas/etapas/preview/{PreviewID}");

            var RI = new RequestInfo(Url);
            RI.Headers.Add("Authorization", "token " + this.ObterToken());

            var Ret = await Url.GetAsync(RI);
            ParsearDados(Ret.Retorno);

            return Page();
        }

        private void ParsearDados(string Dados)
        {
            var JData = JObject.Parse(Dados);

            this.PreviewHtml = JData.Value<string>("contentHtml");

            this.LogoSrc = JData.Value<string>("logo") ?? "/assets/images/default-logo.png";
            this.Rodape = JData.Value<string>("rodape");

            this.BotaoDisableClass = JData.Value<bool>("ehRequerido") ? "disabled" : "";

        }



        public string PreviewHtml { get; private set; }
        public string LogoSrc { get; private set; }
        public string Rodape { get; private set; }
        public string BotaoDisableClass { get; private set; }
    }
}

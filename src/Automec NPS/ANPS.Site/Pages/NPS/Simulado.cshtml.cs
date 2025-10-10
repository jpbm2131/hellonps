using ANPS.Site.Core.Models.NPS;
using ANPS.Site.Core.Pages;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;

namespace ANPS.Site.Pages.NPS
{
    public class SimuladoModel : AuthPage
    {
        public SimuladoModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public async Task<IActionResult> OnGetAsync(int PesquisaID)
        {

            var PesquisaRet = await ObterAPIItem<NPSUIData>($"/v1/pesquisas/simulacao/{PesquisaID}");
            if (!PesquisaRet) SetarPaginaErro();

            ParsearDados(PesquisaRet.Retorno);

            return Page();
        }

        private void ParsearDados(NPSUIData Dados)
        {
            this.PreviewHtml = Dados.HtmlEtapas;

            this.LogoSrc = RecriarBase64Logo(Dados.Pesquisa.Logo, Dados.Pesquisa.LogoMime) ?? "/assets/images/default-logo.png";
            this.Rodape = Dados.Pesquisa.TextoRodape ?? string.Empty;

        }

        private string RecriarBase64Logo(string Logo, string LogoMime)
        {
            if (Logo.IsNullOrEmpty()) return null;

            return $"data:{LogoMime};base64,{Logo}";

        }

        private void SetarPaginaErro()
        {
            throw new NotImplementedException();
        }

        public string Rodape { get; set; }
        public string PreviewHtml { get; set; }
        public string LogoSrc { get; set; }


    }
}

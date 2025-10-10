using ANPS.Shared.Helpers;
using ANPS.Site.Core.Models.NPS;
using ANPS.Site.Core.Pages;
using ANPS.Site.Sistema.Rest;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;

namespace ANPS.Site.Pages.NPS
{
    [PageTitle("NPS")]
    public class NPSModel : APPPage
    {
        public NPSModel(Sistema.Sistema Sistema) : base(Sistema)
        {

        }

        public async Task<IActionResult> OnGetAsync(string PesquisaCode)
        {

            if (!PesquisaCodeHelper.ValidarCodigoDePesquisa(PesquisaCode))
            {
                Log.Error("Código de pesquisa {Codigo} inválido", PesquisaCode);
                return Redirect("/codigo-invalido");
            }

            var PesquisaRet = await ObterAPIItem<NPSUIData>($"/v1/nps/{PesquisaCode}");
            if (!PesquisaRet)
            {
                if (PesquisaRet.Exception is APIRequestErroException Rex)
                {
                    if (Rex.ErrorCode == 4000)
                    {
                        return Redirect("/finalizada");
                    }
                }
                return Redirect("/codigo-invalido?c=" + PesquisaCode);
            }

            ParsearDados(PesquisaRet.Retorno);
            this.NPSCode = PesquisaCode;

            InserirScriptsDePagina();

            return Page();

        }

        private void InserirScriptsDePagina()
        {
            var Script = $"window.appConfigs = {{ apis: {{apiUrl:'{Sistema.Configs.API.APIPublicaUrlBase}'}}}};";
            Script += $"window.nps = '{this.NPSCode}';";
            BlocosDeScripts.Add("ScriptsDePagina", new SD.BackOffice.Code.Gerais.BlocoDeScript(Script, SD.BackOffice.Code.Gerais.PosicoesDeScript.PRE_ESSENCIAIS));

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




        public string Rodape { get; set; }
        public bool BotaoDisableClass { get; set; }
        public string PreviewHtml { get; set; }
        public string LogoSrc { get; set; }
        public string NPSCode { get; set; }


        #region Overrides of APPPage

        protected override string ObterToken() => null;

        #endregion

    }
}

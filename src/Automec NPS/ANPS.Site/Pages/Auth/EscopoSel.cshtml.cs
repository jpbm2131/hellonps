using System.Text;
using ANPS.Lib.Bases;
using ANPS.Lib.JsonConverters;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net.Web;

namespace ANPS.Site.Pages.Auth
{
    [PageTitle("Escolha de Cliente")]
    public class EscopoSelModel : AuthPage
    {
        public EscopoSelModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public async Task<IActionResult> OnGet()
        {

            var DadosRet = await this.ObterAPIItem<ObjetoNomeIndex[]>("/v1/auth/escopos", new ObjetoNomeIndexJsonConverter());
            if (!DadosRet) return Redirect("/static/erro-tecnico");

            if (DadosRet.Retorno.Length == 1) return await RedirecionarIndex(DadosRet.Retorno.First());
            if (DadosRet.Retorno.Length == 0) return Redirect("/auth/sem-cliente");

            Response.Cookies.Append("mca", "true");
            PopularCombo(DadosRet.Retorno);

            return Page();
        }

        private async Task<IActionResult> RedirecionarIndex(ObjetoNomeIndex Escopo)
        {

            var Params = new Dictionary<string, string>()
            {
                {"ClienteID",Escopo.RegistroID.ToString()}
            };

            var Ret = await this.API.SendForm(HttpPostMetodos.POST, "/v1/auth/sessao/cliente/", Params, this.ObterToken(), false);
            if (!Ret) return Redirect("/erro");

            var Token = JToken.Parse(Ret.Retorno)["payload"]["token"].Value<string>();

            Response.Cookies.Append(Sistema.Configs.Auth.CookieNome, Token);


            return Redirect("/");

        }

        private void PopularCombo(ObjetoNomeIndex[] ListaEscopos)
        {

            var SB = new StringBuilder();
            SB.Append("<option data-nulloption=\"true\" selected>Selecione o estabelecimento</option>");

            foreach (var Item in ListaEscopos)
            {
                SB.Append($"<option value=\"{Item.RegistroID}\">{Item.Nome}</option>");
            }

            this.ComboOptions = new LiteralWebControl(SB.ToString());

        }

        public LiteralWebControl ComboOptions { get; private set; }
    }
}

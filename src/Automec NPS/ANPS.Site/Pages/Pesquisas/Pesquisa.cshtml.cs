using System.Text;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Site.Core.Models.Pesquisas;
using ANPS.Site.Core.Pages;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;
using SD.BackOffice.Code.Gerais;

namespace ANPS.Site.Pages.Pesquisas
{
    [PageTitle("Pesquisa")]
    public class PesquisaModel : AuthPage
    {
        public PesquisaModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public bool EhNovo { get; private set; }

        public async Task<IActionResult> OnGetAsync(int? PesquisaID)
        {
            if (PesquisaID.HasValue)
            {
                var Ret = await CarregarPesquisa(PesquisaID).IgnoreCtx();
                if (!Ret)
                {
                    if (Ret.Exception is NotFoundException) return Redirect("/pesquisas/pesquisas");
                    return Redirect("/erro");
                }

                AdicionarFrontData(this.Dados.Pesquisa.RegistroID);

            } else
            {
                AdicionarFrontData(0);
            }

            this.EhNovo = !PesquisaID.HasValue;
            return Page();

        }

        private void AdicionarFrontData(int PesquisaID)
        {
            var SB = new StringBuilder();

            //SB.Append("<script>");

            SB.Append("window.frontData = {");
            SB.Append($"pesquisaID:{PesquisaID}");
            SB.Append("}");
            //SB.Append("</script>");

            var Bloco = new BlocoDeScript(SB.ToString(), PosicoesDeScript.PRE_SCRIPTS_PAGINA);

            this.BlocosDeScripts.Add("FrontData", Bloco);

        }

        private async Task<RetOk> CarregarPesquisa(int? PesquisaID)
        {
            var DadosRet = await ObterAPIItem<PesquisaCompose>($"/v1/pesquisas/pesquisa/{PesquisaID}");
            if (!DadosRet) return new RetOk(new NotFoundException("Pesquisa não encontrada"));

            this.Dados = DadosRet.Retorno;
            return new RetOk();
        }

        public PesquisaCompose Dados { get; private set; }
    }
}

using System.Text;
using System.Web;
using ANPS.Site.Core.Models.Estrutural;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Gerenciamento de Departamentos")]
    public class DepartamentosModel : AuthPage
    {
        public DepartamentosModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        protected override bool ConfirmarPermissao()
        {
            return this.Sessao.EhPermitido("gerenciar_estrutura");
        }

        public async Task OnGetAsync()
        {

            var EstabelecimentosRet = await ObterAPIItem<Estabelecimento[]>("/v1/estrutural/estabelecimentos");
            if (!EstabelecimentosRet)
            {
                this.HttpContext.Response.Redirect("/erro");
                return;
            }

            MontarEstabelecimentosOptions(EstabelecimentosRet.Retorno);
        }

        private void MontarEstabelecimentosOptions(Estabelecimento[] Estabelecimentos)
        {

            var SB = new StringBuilder();
            if (!Estabelecimentos.SafeAny())
            {
                SB.Append("<option data-nulloption=\"true\" selected>Adicionar Novo \u27a1\ufe0f</option>");
                this.OptionsEstabelecimentos = new LiteralWebControl(SB.ToString());
                return;
            }

            SB.Append("<option data-nulloption=\"true\" selected>Selecione</option>");

            foreach (var Departamento in Estabelecimentos)
            {
                SB.Append($"<option value=\"{Departamento.RegistroID}\" class=\"js-null-option\">{HttpUtility.HtmlDecode(Departamento.Nome)}</option>");
            }

            this.OptionsEstabelecimentos = new LiteralWebControl(SB.ToString());

        }

        public LiteralWebControl OptionsEstabelecimentos { get; private set; }
    }
}

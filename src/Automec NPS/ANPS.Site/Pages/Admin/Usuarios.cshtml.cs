using System.Text;
using ANPS.Lib.JsonConverters;
using ANPS.Shared.Sessao;
using ANPS.Site.Core.Models.Identidades;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using ANPS.Site.Core.WebControls.Grids;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Auth.Permissoes;
using Pnukee.Framework.Net;
using SD.BackOffice.Code.Gerais;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Usuários")]
    public class UsuariosModel : AuthPage
    {
        public UsuariosModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        protected override bool ConfirmarPermissao()
        {
            return this.Sessao.EhPermitido("gerenciar_usuarios");
        }

        public async Task<IActionResult> OnGetAsync()
        {

            var OpersRet = await ObterAPIItem<OperadorItem[]>("/v1/identidades/usuarios", new EnumInfoJsonConverter<ClassesDeAcesso>());
            if (!OpersRet)
            {
                Log.Error(OpersRet.Exception, "Falha carregando os operadores");
                return Redirect("/erro-ocorrido");
            }

            var P = PermissoesCache.ObterOuInstanciar(Sistema.ObterPermissoesDaAPI)
                .ObterTodasAsPermissoes()
                .Where(x => !x.Interna)
                .ToArray();

            RenderizarPermissoes(P);
            this.GridOperadores = new GridOperadores(OpersRet.Retorno, this.Operador);
            this.AdicionarCurOperado();

            return Page();
        }

        private void AdicionarCurOperado()
        {
            this.BlocosDeScripts.Add("OperadorID", new BlocoDeScript($"window.curOperadorID={this.Operador.OperadorID}", PosicoesDeScript.PRE_SCRIPTS_PAGINA));
        }

        private void RenderizarPermissoes(IPermissao[] Permissoes)
        {
            var PermWC = new WebControl("ul", "perm-list js-prm-list js-permissoes");
            var ProiWC = new WebControl("ul", "perm-list js-prm-list js-proibicoes");

            foreach (IPermissao Permissao in Permissoes)
            {
                PermWC.Controls.Add(CriarLinhaPermissao(Permissao, "Perm_", false));
                ProiWC.Controls.Add(CriarLinhaPermissao(Permissao, "Proib_", true));

            }

            this.Permissoes = PermWC;
            this.Proibicoes = ProiWC;
            this.PreencherComboClasses();
        }

        private void PreencherComboClasses()
        {
            var Vals = Enum.GetValues<ClassesDeAcesso>();

            var SB = new StringBuilder();
            SB.AppendLine("""<option data-nulloption="true">Selecione</option>")""");

            foreach (var Val in Vals)
            {
                if (Val > Sessao.ClasseDeAcesso) continue;
                if (Val <= 0) continue;

                SB.AppendLine($"""<option value="{(int)Val}">{Val.ToNome()}</option>")""");
            }

            this.ComboClassesOptions = SB.ToString();
        }

        public string ComboClassesOptions { get; private set; }

        private WebControl CriarLinhaPermissao(IPermissao Permissao, string IDPrefixo, bool Dangered)
        {
            var Css = Dangered ? "form-check-input-danger" : "form-check-input-success";
            Css += " js-" + IDPrefixo.Replace("_", "-item").ToLowerInvariant();

            var Li = new WebControl("li");
            var DivCheck = Li.Append("div", "form-check form-switch mb-2");
            DivCheck.Append("input", $"form-check-input {Css}", [
                new TagAttribute("type", "checkbox"),
                new TagAttribute("id", IDPrefixo + Permissao.Key.ToLowerInvariant().Replace(" ", "_")),
                new TagAttribute("value", Permissao.PermissaoID.ToString())
            ]);

            DivCheck.Append("label", "form-check-label fw-semibold", new TagAttribute("for", IDPrefixo + Permissao.Key.ToLowerInvariant().Replace(" ", "_")))
                .InserirTexto(Permissao.Nome);

            Li.Append("div").InserirTexto(Permissao.Descricao);

            return Li;


        }

        public WebControl Permissoes { get; private set; }
        public WebControl Proibicoes { get; private set; }

        public GridOperadores GridOperadores { get; private set; }
    }
}

using ANPS.Shared.Sessao;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;

namespace ANPS.Site.Pages.Tecnico
{
    [PageTitle("Menu Maker")]
    public class MenuMakerModel : AuthPage
    {

        public MenuMakerModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public IActionResult OnGet()
        {
            //if (Sessao.Operador.ClasseAcesso != ClassesDeAcesso.TECNICO) return Redirect("/auth/sempermissao");
            //if (!Sessao.Operador.Permite("gerenciar-menu")) return Redirect("/auth/sempermissao");

            return Page();
        }


        #region Overrides of PageLayout

        protected Guid ObterMenuID()
        {
            return new Guid("bb660eb1-4cbf-4ff9-b9c7-fb4bb1514e50");
        }

        #endregion

        public WebControl ComboClasse => CriarComboClassesDeAcesso();

        private WebControl CriarComboClassesDeAcesso()
        {
            var Ret = new WebControl("select", "form-select");

            var Values = Enum.GetValues<ClassesDeAcesso>();

            foreach (ClassesDeAcesso Classe in Values)
            {
                Ret.Append("option", null, new TagAttribute("value", ((int)Classe).ToString())).InserirTexto(Classe.ToNome());
            }

            Ret.Controls[0].AddAttribute(new TagAttribute("selected"));

            return Ret;
        }


    }
}

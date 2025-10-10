using ANPS.Shared.Sessao;
using ANPS.Site.Core.Models.Identidades;
using ANPS.Site.Sistema.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls.Grids
{
    public class GridOperadores : GridWebControlBase<OperadorItem>
    {
        private readonly Operador _Operador;

        public GridOperadores(IEnumerable<OperadorItem> Dados, Operador Operador) : base(Dados)
        {
            _Operador = Operador ?? throw new ArgumentNullException(nameof(Operador));
        }



        #region Overrides of GridWebControlBase<OperadorItem>

        protected override GridRow ObterHeaderRow(IEnumerable<OperadorItem> Dados)
        {
            return new GridRow("Usuario,Perfil,");
        }

        protected override GridRow ObterDataRow(OperadorItem DataItem)
        {
            var Ret = new GridRow(
                CriarCellUser(DataItem),
                CriarBadgeClasseAcesso(DataItem.ClasseDeAcesso),
                CriarCellBloiqueio(DataItem.Bloqueado));


            Ret.AddAttribute(new TagAttribute("data-id", DataItem.RegistroID.ToString()));
            return Ret;

        }

        private GridCel CriarCellBloiqueio(bool Bloqueado)
        {
            if (!Bloqueado) return new GridCel();
            return new GridCel(new WebControl("span", "badge bg-danger").InserirTexto("BLOQUEADO"));
        }

        private GridCel CriarBadgeClasseAcesso(ClassesDeAcesso ClasseDeAcesso)
        {
            return new GridCel(new WebControl("span", $"badge badge-ca badge-ca-{(int)ClasseDeAcesso} js-classe-acesso").InserirTexto(ClasseDeAcesso.ToNome()));
        }

        private GridCel CriarCellUser(OperadorItem DataItem)
        {
            var Div = new WebControl("div");
            Div.Append("div", $"avatar rounded-circle avatar-{(int)DataItem.ClasseDeAcesso} me-2 text-center js-avatar")
                .Append("i", "ph ph-user");
            Div.Append("span", "nome js-nome").InserirTexto(DataItem.Nome);

            return new GridCel(Div);
        }

        #endregion
    }
}

using ANPS.Site.Core.Models.Pesquisas;

namespace ANPS.Site.Core.WebControls.Grids
{
    public class GridPesquisas : GridWebControlBase<PesquisaViewModel>
    {
        public GridPesquisas(IEnumerable<PesquisaViewModel> Dados) : base(Dados)
        {
        }


        #region Overrides of GridWebControlBase<PesquisaViewModel>

        protected override GridRow ObterHeaderRow(IEnumerable<PesquisaViewModel> Dados)
        {
            return new GridRow("Pesquisa,Descrição,Criação,Revisão");
        }

        protected override GridRow ObterDataRow(PesquisaViewModel DataItem)
        {
            var Ret = new GridRow(
                 DataItem.Nome,
                 DataItem.Descricao,
                 DataItem.Criacao.ToShortDateString(),
                 DataItem.Revisao.ToShortDateString()
            );

            Ret.AddAttributes([
                new TagAttribute("data-registro-id", DataItem.RegistroID.ToString()),
                new TagAttribute("data-registro-ativa", DataItem.Ativa.ToString()),
            ]);

            return Ret;
        }

        #endregion
    }
}

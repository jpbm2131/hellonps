using ANPS.Site.Core.Models.Clientes;

namespace ANPS.Site.Core.WebControls.Grids
{
    public class GridOutliersNPS : GridWebControlBase<NPSOutLier>
    {
        public GridOutliersNPS(IEnumerable<NPSOutLier> Dados) : base(Dados, false, false, false)
        {

        }

        protected override GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            DefaultConfigs.Hover = false;
            DefaultConfigs.Tamanho = TamanhosGrid.MINI;
            DefaultConfigs.ZebradoLinhas = false;

            return DefaultConfigs;
        }
        protected override GridRow ObterHeaderRow(IEnumerable<NPSOutLier> Dados)
        {
            return new GridRow("Campanha", "NPS:C");
        }

        protected override GridRow ObterDataRow(NPSOutLier DataItem)
        {

            var Link = new WebControl("a", null, new TagAttribute("href", $"/campanha/{DataItem.Campanha.RegistroID}")).InserirTexto(DataItem.Campanha.Nome);
            return new GridRow(Link, new GridCel(DataItem.NPS.ToString(), Alinhamento.CENTRO, "fw-semibold"));
        }
    }
}

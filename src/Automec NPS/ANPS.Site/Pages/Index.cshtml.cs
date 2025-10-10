using ANPS.Site.Core.Models.Clientes;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls.Grids;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Pnukee.Framework.Net;

namespace ANPS.Site.Pages
{
    [PageTitle("Sistema NPS")]
    public class IndexModel : AuthPage
    {
        public IndexModel(Sistema.Sistema Sistema) : base(Sistema)
        {

        }
        public async Task<IActionResult> OnGetAsync(int CampanhaID)
        {

            var DadosRet = await ObterAPIItem<DashHome>("/v1/clientes/dashboard/home");
            if (!DadosRet.Sucesso)
            {
                this.ErroData = true;
                return Page();
            }

            this.Dados = DadosRet.Retorno;
            this.GridOutliers = new GridOutliersNPS(Dados.Outliers);

            MontarJsonGrafico();

            return Page();
        }

        private void MontarJsonGrafico()
        {

            var Obj = new
            {
                nps = Dados.NPS,
                historico = new
                {
                    meses = Dados.Historico.Select(ObterHistoricoData),
                    dados = Dados.Historico.Select(X => X.NPS)
                }
            };

            this.JsonGrafico = JsonConvert.SerializeObject(Obj);

        }

        private object ObterHistoricoData(HistoricoNPS Item) => Item.DataReferencia.ToString("MMM/yy").PCase().Replace(".", "");

        public bool ErroData { get; set; }

        public DashHome Dados { get; private set; }
        public GridOutliersNPS GridOutliers { get; set; }
        public string JsonGrafico { get; set; }
    }
}

using ANPS.Site.Core.Models.Pesquisas;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls.Grids;
using Microsoft.AspNetCore.Mvc;

namespace ANPS.Site.Pages.Pesquisas
{
    [PageTitle("Pesquisas")]
    public class PesquisasModel : AuthPage
    {
        public PesquisasModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var PesquisasRet = await ObterAPIItem<PesquisaViewModel[]>("/v1/pesquisas");
            if (!PesquisasRet) return Redirect("/erro");

            this.Grid = new GridPesquisas(PesquisasRet.Retorno.OrderBy(X => X.Nome));
            this.ContemPesquisa = PesquisasRet.Retorno.Any();

            return Page();
        }

        public GridPesquisas Grid { get; private set; }
        public bool ContemPesquisa { get; private set; }
    }
}

using ANPS.Lib.JsonConverters;
using ANPS.Shared.DTOs.NPS;
using ANPS.Site.Core.Models.Campanha;
using ANPS.Site.Core.Pages;
using ANPS.Site.Core.WebControls;
using ANPS.Site.Sistema.Rest;
using Microsoft.AspNetCore.Mvc;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Campanhas")]
    public class CampanhasModel : AuthPage
    {
        public CampanhasModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var DadosRet = await ObterAPIItem<CampanhaViewModel[]>("/v1/campanhas",
                new EnumInfoJsonConverter<NPSAvais>()
            );

            var ErroCode = 0;

            if (!DadosRet)
            {
                if (DadosRet.Exception is not APIRequestErroException REx)
                {
                    return Redirect("/erro");
                }


                ErroCode = REx.ErrorCode;

            }



            if (ErroCode == 0)
            {
                this.CardsCampanhas = new CardsCampanhasWebControl(DadosRet.Retorno);
                this.PermiteCriarCampanha = Sessao.EhPermitido("criar_campanha");
            }
            else
            {
                if (ErroCode == 5000) this.ExibirNaoAssociadoDpto = true;
                this.PermiteCriarCampanha = false;
            }


            return Page();

        }

        public bool ExibirNaoAssociadoDpto { get; set; }

        public CardsCampanhasWebControl CardsCampanhas { get; private set; }
        public bool PermiteCriarCampanha { get; private set; }
    }
}

using ANPS.Site.Core.Pages;

namespace ANPS.Site.Pages.Static
{

    [PageTitle("Erro Ocorrido")]
    public class ErroTecnicoModel : AuthPage
    {
        public ErroTecnicoModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public void OnGet()
        {
        }


    }
}

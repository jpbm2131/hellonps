using ANPS.Site.Core.Pages;

namespace ANPS.Site.Pages.Auth
{
    [PageTitle("Definir senha")]
    public class DefinirSenhaModel : AuthPage
    {
        public DefinirSenhaModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public void OnGet()
        {
        }
    }
}

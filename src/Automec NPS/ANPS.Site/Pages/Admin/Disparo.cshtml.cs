using ANPS.Site.Core.Pages;

namespace ANPS.Site.Pages.Admin
{
    [PageTitle("Disparo")]
    public class DisparoModel : AuthPage
    {
        public void OnGet()
        {
        }

        public DisparoModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }
    }
}

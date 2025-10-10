using ANPS.Site.Core.Pages;

namespace ANPS.Site.Pages.Auth
{
    [PageTitle("Login")]
    public class LoginModel : APPPage
    {
        public void OnGet()
        {
        }

        public LoginModel(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of APPPage

        protected override string ObterToken() => null;

        #endregion
    }
}

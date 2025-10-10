using ANPS.Site.Core.Menu;

namespace ANPS.Site.Core.WebControls.MainMenu
{
    public class SubMenusWebControl : WebControl
    {

        private readonly MenuItem _MenuItem;

        public SubMenusWebControl(MenuItem MenuItem) : base("ul", "nav-group-sub collapse")
        {
            _MenuItem = MenuItem;
        }

        protected override void ContruirComponente()
        {

            foreach (var MenuItem in _MenuItem.SubMenus)
            {
                if (MenuItem.InicioDeGrupo)
                {
                    this.Controls.Add(new WebControl("li", "nav-item-divider"));
                }
                this.Controls.Add(new MenuItemWebControl(MenuItem));
            }

        }

    }
}

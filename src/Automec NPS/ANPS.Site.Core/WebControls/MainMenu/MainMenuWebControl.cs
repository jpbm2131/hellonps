using ANPS.Site.Core.Menu;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls.MainMenu
{
    internal class MainMenuWebControl : WebControl
    {
        private readonly MenuItem[] _Menus;

        public MainMenuWebControl(MenuItem[] Menu) : base("ul", "nav nav-sidebar", new TagAttribute("data-nav-type", "accordion"))
        {
            _Menus = Menu;
        }

        protected override void ContruirComponente()
        {
            if (this.Menus.SafeCount() == 0)
            {
                this.Controls.Add(new LiteralWebControl("<!-- Instancias de menus não foram fornecidas ao webcontrol -->"));
                return;
            }
            ;

            this.MontarMenu();
        }

        private void MontarMenu()
        {


            foreach (var Menu in _Menus)
            {
                AdicionarMenu(Menu);
            }


        }

        private void AdicionarMenu(MenuItem Menu)
        {

            if (Menu.InicioDeGrupo)
            {
                this.Controls.Add(new WebControl("li", "nav-item-divider"));
            }

            MenuItemWebControl Ret;

            Ret = new MenuItemWebControl(Menu);

            this.Controls.Add(Ret);

            foreach (var SubMenu in Menu.SubMenus)
            {

                this.Controls.Add(new MenuItemWebControl(SubMenu));
            }



        }

        private MenuItem[] Menus => _Menus;

    }
}

using ANPS.Site.Core.Menu;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls.MainMenu
{
    internal class MenuItemWebControl : WebControl
    {

        private readonly MenuItem _MenuItem;

        public MenuItemWebControl(MenuItem MenuItem) : base("li")
        {
            _MenuItem = MenuItem;

        }

        public MenuItem ObterMenuItem()
        {
            return _MenuItem;
        }


        public string Caption => _MenuItem.Caption;
        public string IconClass => _MenuItem.Icone;
        public string HRef => _MenuItem.Link.IsNullOrEmpty() ? "#" : _MenuItem.Link;


        protected override void ContruirComponente()
        {

            this.ID = "mn_" + _MenuItem.ID.ToString().ToLowerInvariant();

            if (_MenuItem.Root)

            {
                this.AddAttribute(new TagAttribute("data-menu-root", "1"));

                this.AddClass("nav-item-header pt-0");
                this.Append("div", "text-uppercase fs-sm lh-sm opacity-50 sidebar-resize-hide").InserirTexto(this.Caption);
                base.Append("i", "ph-dots-three sidebar-resize-show");


            } else
            {
                this.AddClass("nav-item");

                var Link = HRef;

                if (!HRef.Contains("#"))
                {
                    Link += "#mn-" + _MenuItem.ID.ToString().ToLowerInvariant();
                }

                var A = this.Append("a", "nav-link", new TagAttribute("href", Link));

                if (!this.IconClass.IsNullOrEmpty())
                {
                    A.Append("i", this.IconClass);
                }

                A.Append("span").InserirTexto(this.Caption);



                if (_MenuItem.SubMenus.SafeCount() > 0)
                {

                    this.AddClass("nav-item-submenu");
                    this.Controls.Add(new SubMenusWebControl(_MenuItem));
                }

            }


        }


    }
}
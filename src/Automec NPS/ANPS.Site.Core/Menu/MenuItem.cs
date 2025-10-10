using ANPS.Shared.Sessao;
using ANPS.Site.Sistema.Interfaces;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.Menu
{
    public class MenuItem : ICloneable, IMenuItem
    {
        private bool _Visivel = true;
        private string[] _Permissoes;
        //private Guid _PrivID = Guid.NewGuid();

        public int[] FranquiaIDs { get; set; }
        public Guid ID { get; set; }
        public string Caption { get; set; }
        public string Icone { get; set; }
        public string Link { get; set; }
        public bool InicioDeGrupo { get; set; }
        public ClassesDeAcesso ClasseDeAcesso { get; set; }

        public string[] Permissoes
        {
            get => _Permissoes;
            set
            {
                if (value.SafeCount() == 0)
                {
                    _Permissoes = null;
                    return;
                }
                var PermissoesItems = value.ToList();
                PermissoesItems.RemoveAll(X => X is null || X.IsNullOrEmpty());
                if (PermissoesItems.Count == 0)
                {
                    _Permissoes = null;
                    return;
                }

                _Permissoes = PermissoesItems.ToArray();
            }
        }

        public MenuItem[] SubMenus { get; set; }
        public bool Valido => Validate();
        public bool Root => Parent is null;
        public bool Leaf => SubMenus.SafeCount() == 0;
        public bool Visivel
        {
            get => _Visivel && Valido;
            set => _Visivel = value;
        }

        private bool Validate()
        {

            var Ret = !Caption.IsNullOrEmpty();

            Ret = Ret && (SubMenus.SafeCount() > 0 || !Link.IsNullOrEmpty());
            if (Ret && SubMenus.SafeCount() > 0)
            {
                Ret = SubMenus.Any(X => X.Visivel);
            }
            return Ret;

        }



        public bool TentarMesclar(MenuItem Menu)
        {
            if (ID.Equals(Menu.ID)) return true;
            if (!Semelhante(Menu))
            {
                return false;
            }

            if (!Valido || !Menu.Valido)
            {
                return false;
            }

            Assign(Menu);
            AppendSubMenus(Menu);

            return true;
        }

        private void AppendSubMenus(MenuItem Menu)
        {

            if (Menu.SubMenus.SafeCount() == 0) return;
            if (SubMenus.SafeCount() == 0)
            {
                SubMenus = Menu.SubMenus;
                return;
            }

            var MeusSubMenus = new List<MenuItem>();
            var NovosSubMenus = new List<MenuItem>();
            foreach (var MySubMenu in SubMenus)
            {
                foreach (var SubMenu in Menu.SubMenus)
                {
                    if (!MySubMenu.TentarMesclar(SubMenu))
                    {

                        if (!NovosSubMenus.Any(X => X.Semelhante(SubMenu)))
                        {
                            NovosSubMenus.Add(SubMenu);

                        }

                    }

                    MeusSubMenus.Add(MySubMenu);
                }

            }

            NovosSubMenus.RemoveAll(X => !X.Visivel || MeusSubMenus.Any(X.Semelhante));

            if (NovosSubMenus.Count > 0)
            {

                MeusSubMenus.AddRange(NovosSubMenus);
            }

            SubMenus = MeusSubMenus.ToArray();

        }

        private void Assign(MenuItem Menu)
        {
            if (Menu.Permissoes.SafeCount() > 0)
            {
                var P = Permissoes.ToList();
                P.AddRange(Menu.Permissoes);

                Permissoes = P.ToArray();

            }

            Icone = Menu.Icone;
            InicioDeGrupo = Menu.InicioDeGrupo;
            Link = Menu.Link;
            Visivel = Menu.Visivel;
            ClasseDeAcesso = Menu.ClasseDeAcesso;

        }

        public bool Semelhante(MenuItem Menu)
        {
            return Caption.Equals(Menu.Caption, StringComparison.OrdinalIgnoreCase);
        }

        private void SetParent(MenuItem ParentMenu)
        {
            this.Parent = ParentMenu;
            SetarParentsNosSubMenus();

        }

        public MenuItem Parent { get; private set; }

        public void SetarParentsNosSubMenus()
        {
            if (SubMenus.SafeCount() == 0) return;

            foreach (var SubMenu in SubMenus)
            {
                SubMenu.SetParent(this);
            }
        }

        #region Implementation of ICloneable

        public object Clone()
        {
            var Ret = (MenuItem)MemberwiseClone();
            if (Ret.SubMenus.SafeCount() > 0)
            {
                Ret.SubMenus = Ret.SubMenus.Select(X => (MenuItem)X.Clone()).ToArray();
            }

            return Ret;
        }

        #endregion

        public override string ToString()
        {
            return this.Caption;
        }
    }
}

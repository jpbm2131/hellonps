using ANPS.Shared.Sessao;
using ANPS.Site.Sistema.Interfaces;
using ANPS.Site.Sistema.Sessao;
using Pnukee.Auth.Permissoes;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Site.Core.Menu
{
    internal class ControladorDeMenus
    {
        private readonly Sessao _Sessao;
        private readonly IPermissao[] _PermissoesDoSistema;
        private readonly MenuItem[] _Menus;
        private MenuItem[] _Sanitizado;

        public ControladorDeMenus(IMenuItem[] Menus, Sessao Sessao, IPermissao[] PermissoesDoSistema)
        {
            _Menus = Menus.Cast<MenuItem>().ToArray();
            _Sessao = Sessao;
            _PermissoesDoSistema = PermissoesDoSistema;
        }


        public MenuItem[] ObterMenus()
        {
            return _Sanitizado ??= this.Sanitizar();
        }

        private MenuItem[] Sanitizar()
        {
            var Ret = InvalidarPorPermissoes();
            return this.RemoverInvisiveis(Ret);
        }

        private MenuItem[] RemoverInvisiveis(MenuItem[] Menus)
        {
            if (Menus is null) return null;

            var ColRet = new List<MenuItem>();
            foreach (var MenuItem in Menus)
            {
                MenuItem.SubMenus = RemoverInvisiveis(MenuItem.SubMenus);

                if (MenuItem.Visivel)
                {
                    ColRet.Add(MenuItem);
                }
            }

            return ColRet.ToArray();
        }

        private MenuItem[] InvalidarPorPermissoes()
        {
            var Permissoes = _PermissoesDoSistema.Where(X => _Sessao.PermissoesIDs.Any(Y => Y.Equals(X.PermissaoID))).Select(X => X.Key).ToList();
            var Proibicoes = _PermissoesDoSistema.Where(X => _Sessao.ProibicoesIDs.Any(Y => Y.Equals(X.PermissaoID))).Select(X => X.Key).ToArray();

            Permissoes.RemoveAll(X => Proibicoes.Any(Y => Y.Equals(X, StringComparison.OrdinalIgnoreCase)));

            return InvalidarMenus(_Menus, Permissoes.ToArray(), Proibicoes);

        }

        private MenuItem[] InvalidarMenus(MenuItem[] MenuItems, string[] Permissoes, string[] Proibicoes)
        {

            if (_Sessao is null) return null;

            if (MenuItems is null) return null;

            var ColRet = new List<MenuItem>();

            foreach (var MenuItem in MenuItems)
            {
                //Trabalha permissões do menu se houver;
                if (!MenuItem.Permissoes.SafeAny())
                {
                    AdicionarMenuComPermissoes(MenuItem, Permissoes, Proibicoes, ColRet);
                    continue;
                }

                //Verifica se o menu é proibido e oculta se for
                InvalidarMenuSeProibido(MenuItem, Proibicoes);
                if (!MenuItem.Visivel) continue;

                if (_Sessao.Operador.ClasseAcesso == ClassesDeAcesso.TECNICO)
                {
                    LiberarMenuTecnico(MenuItem, Permissoes, Proibicoes, ColRet);
                    continue;
                }

                var Permitido = MenuItem.Permissoes.Any(X => Permissoes.Any(Y => X.Equals(Y, StringComparison.OrdinalIgnoreCase)));
                if (!Permitido)
                {
                    Permitido = PermitirPorClasseDeAcesso(MenuItem);
                }

                MenuItem.Visivel = Permitido;

                if (Permitido) MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);

                ColRet.Add(MenuItem);

            }

            return ColRet.ToArray();
        }

        private bool PermitirPorClasseDeAcesso(MenuItem MenuItem)
        {
            if (!MenuItem.Permissoes.SafeAny()) return true;

            var CurClasse = _Sessao.ClasseDeAcesso;
            var Permissoes = _PermissoesDoSistema.Where(X => MenuItem.Permissoes.Any(Y => X.Key.Equals(Y, StringComparison.OrdinalIgnoreCase)));

            return Permissoes.Any(X => X.ObterClasseDeAcesso() < (int)CurClasse);

        }

        private void LiberarMenuTecnico(MenuItem MenuItem, string[] Permissoes, string[] Proibicoes, List<MenuItem> ColRet)
        {

            if (MenuItem.FranquiaIDs is null)
            {
                MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                ColRet.Add(MenuItem);
                return;
            }

            if (_Sessao.Cliente is null)
            {
                if (!MenuItem.FranquiaIDs.SafeAny())
                {
                    MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                    ColRet.Add(MenuItem);
                    return;
                }
            }

            if (MenuItem.FranquiaIDs.Any(X => X.Equals(_Sessao.ClienteID)))
            {
                MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                ColRet.Add(MenuItem);
            }


        }

        private void InvalidarMenuSeProibido(MenuItem MenuItem, string[] Proibicoes)
        {
            if (!MenuItem.Permissoes.SafeAny()) return;

            var Proibido = MenuItem.Permissoes.Any(X => Proibicoes.Any(Y => X.Equals(Y, StringComparison.OrdinalIgnoreCase)));
            if (Proibido) MenuItem.Visivel = false;

        }


        private void AdicionarMenuComPermissoes(MenuItem MenuItem, string[] Permissoes, string[] Proibicoes, List<MenuItem> ColRet)
        {
            if (MenuItem.FranquiaIDs is null)
            {
                MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                ColRet.Add(MenuItem);
                return;
            }

            if (_Sessao.Cliente is null)
            {
                if (!MenuItem.FranquiaIDs.SafeAny())
                {
                    MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                    ColRet.Add(MenuItem);
                }

                return;
            }

            if (MenuItem.FranquiaIDs.Any(X => X.Equals(_Sessao.ClienteID)))
            {
                MenuItem.SubMenus = InvalidarMenus(MenuItem.SubMenus, Permissoes, Proibicoes);
                ColRet.Add(MenuItem);
            }


        }
    }
}

using ANPS.Shared.Sessao;
using ANPS.Site.Core.Menu;
using ANPS.Site.Core.WebControls;
using ANPS.Site.Core.WebControls.MainMenu;
using ANPS.Site.Sistema.Sessao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Pnukee.Auth;

namespace ANPS.Site.Core.Pages
{
    [Authorize]
    public abstract class AuthPage : APPPage
    {
        private MainMenuWebControl _MenuWebControl;
        private MenuItem[] _MenuItens;
        public bool EhMCA => this.Request.Cookies?.Any(X => X.Key.Equals("mca", StringComparison.InvariantCultureIgnoreCase)) ?? false;

        protected AuthPage(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        public override void OnPageHandlerExecuting(PageHandlerExecutingContext Context)
        {
            if (!DefinirSessao(Context))
            {
                Context.Result = new RedirectResult("/login");
                return;
            }

            if (!ConfirmarPermissao())
            {
                Context.Result = new RedirectResult("/SemPermissao");
                return;
            }

            if (this.Sessao.Flags.HasFlag(AutenticacaoFlags.REQUER_TROCAR_SENHA))
            {
                if (
                    !Context.HttpContext.Request.Path.StartsWithSegments("/auth/definirsenha") &&
                    !Context.HttpContext.Request.Path.StartsWithSegments("/auth/escoposel")
                    )
                {
                    Context.Result = new RedirectResult("/auth/definirsenha");
                    return;
                }
            }


            CarregarMenu();
            base.OnPageHandlerExecuting(Context);
        }

        ///<summary>
        /// Confirma se a permissão para executar uma operação está concedida.
        /// </summary>
        /// <remarks>
        /// Este método serve como um ponto de extensão para validações de permissão personalizadas.
        /// A implementação padrão retorna true, permitindo que classes derivadas sobrescrevam o comportamento
        /// para adicionar lógica de verificação de permissão específica.
        /// </remarks>
        /// <returns>True se a permissão estiver confirmada, caso contrário false.</returns>
        protected virtual bool ConfirmarPermissao()
        {
            return true;
        }

        private bool DefinirSessao(PageHandlerExecutingContext Context)
        {

            if (!Context.HttpContext.User.Identity?.IsAuthenticated ?? false) return false;
            if (!Context.HttpContext.Items.TryGetValue(AuthConstants.CTX_ITEM_SESSAO, out var CtxSessao)) return false;

            this.Sessao = CtxSessao as Sessao;
            return this.Sessao is not null;


        }
        protected override string ObterToken() => this.Sessao.Token;

        private void CarregarMenu()
        {

            if (Sessao.Cliente is null) return;
            _MenuItens = new ControladorDeMenus(Sistema.MenuProvider.ObterMenus(), this.Sessao, Sistema.ObterPermissoesDaAPI().GetAwaiter().GetResult()).ObterMenus();

        }
        public Sessao Sessao { get; private set; }
        public Operador Operador => Sessao.Operador;
        public Cliente Cliente => Sessao.Cliente;
        public WebControl Menu => _MenuWebControl ??= new MainMenuWebControl(_MenuItens);

        public string APPNome => Sistema.Configs.AppNome;

        /// <summary>
        /// Seta o menu como comprimido (Somente ícones)
        /// </summary>
        public bool MenuComprimido { get; set; }


    }

}

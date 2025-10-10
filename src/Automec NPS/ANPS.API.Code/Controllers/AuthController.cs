using ANPS.Lib.Exceptions;
using ANPS.Lib.Rest;
using Pnukee.Auth;
using Pnukee.Framework.Net;

namespace ANPS.API.Code.Controllers
{
    public abstract class AuthController : APPController
    {
        protected AuthController(Sistema.Sistema Sistema) : base(Sistema)
        {
        }

        protected Sistema.Sessao.Sessao Sessao => this.HttpContext.Items[AuthConstants.CTX_ITEM_SESSAO] as Sistema.Sessao.Sessao;

        protected int ClienteID => Sessao?.ClienteID ?? 0;

        protected bool CheckTechView(string SysAuthorization)
        {
#if DEBUG 
            SysAuthorization = SysAuthorization.IsNullOrEmpty() || SysAuthorization == "_" ? $"token {Sistema.Configs.Auth.TechToken}" : SysAuthorization;
#endif

            if (SysAuthorization.IsNullOrEmpty()) return false;
            if (!SysAuthorization.StartsWith("token ", StringComparison.OrdinalIgnoreCase)) return false;
            return SysAuthorization[6..].Equals(Sistema.Configs.Auth.TechToken);
        }

        protected Task<IProtocolo<T>> RequerAcessoTech<T>() where T : class
        {
            return ResponseErro<T>(new APPException("Somente acesso técnico é permitido neste endpoint", HttpStatus: 403, Detalhes: "Forneça o token técnico no header de authorization"));
        }

        protected bool GarantirSessao<T>(out Task<IProtocolo<T>> Retorno) where T : class
        {
            Retorno = null;
            if (ClienteID > 0) return true;

            Retorno = ResponseErro<T>(new InvalidOperationException("É necessário definir o cliente de trabalho para executar a operação"));
            return false;


        }

    }
}
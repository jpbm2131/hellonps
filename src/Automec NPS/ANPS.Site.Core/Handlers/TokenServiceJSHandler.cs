using System.Text;
using ANPS.Site.Sistema.Configs;
using Microsoft.AspNetCore.Http;

namespace ANPS.Site.Core.Handlers
{
    public class TokenServiceJSHandler : HandlerBase
    {
        #region Overrides of HandlerBase

        protected override async Task ProcessarRequisicao()
        {
            try
            {
                var Configs = Context.RequestServices.GetService(typeof(Configs)) as Configs;
                var JS = Encoding.UTF8.GetString(Properties.Resources.TokenService);
                JS = JS.Replace("@@@TOKEN_NOME@@@", Configs.Auth.CookieNome);

                Context.Response.ContentType = "text/javascript; charset=utf-8";
                await Context.Response.WriteAsync(JS);
            } catch (Exception Ex)
            {
                Log.Fatal(Ex, "Não foi possível acessar ou obter dados do arquivo de Script para gerenciamento de token tokenservice.js");
                throw;
            }

        }

        #endregion
    }
}

using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace ANPS.Site.Core.Handlers
{
    public class FrontConfigsCreator
    {

        public static RequestDelegate CriarFrontConfigs => GerarFrontConfigs;

        [AllowAnonymous]
        private static async Task GerarFrontConfigs(HttpContext Context)
        {
            var Sistema = Context.RequestServices.GetService(typeof(Sistema.Sistema)) as Sistema.Sistema;

            var APIUrl = Sistema.Configs.API.APIPublicaUrlBase;
            var CookieSid = Sistema.Configs.Auth.CookieNome;
            var SB = new StringBuilder();

            SB.Append("window.appConfigs = {");
            SB.Append($"apis: {{apiUrl: '{APIUrl}'}},");
            SB.Append($"ckn: '{CookieSid}',");
            SB.Append($"inDebugMode: '{Sistema.Configs.Gerais.ClientEmDebuMode.ToString().ToLower()}'");
            SB.Append("};");

            await Context.Response.WriteAsync(SB.ToString());

        }
    }
}

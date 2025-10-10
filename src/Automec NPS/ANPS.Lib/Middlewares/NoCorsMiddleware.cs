using Microsoft.AspNetCore.Http;
using Pnukee.Framework.Net;

namespace ANPS.Lib.Middlewares
{
    public class NoCorsMiddleware
    {
        public string ConfigTipo { get; }
        private readonly RequestDelegate _Next;


        public NoCorsMiddleware(RequestDelegate Next, string ConfigTipo)
        {
            this.ConfigTipo = ConfigTipo.Replace("\n", string.Empty).Replace("\t", string.Empty);
            _Next = Next;
        }

        public async Task Invoke(HttpContext Context)
        {

            if ((!Context.Request.Headers.Origin.Any() && ConfigTipo.Equals("*")) || ConfigTipo.Equals("*"))
            {
                Context.Response.Headers.Remove("Access-Control-Allow-Origin");
                Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
                Context.Response.Headers.Append("Cors-Control", "Allow");
                AddCorsHeadersAdicionais(Context);

            } else
            {
                var Origem = Context.Request.Headers.Origin.ToString().Replace("https://", string.Empty).ToLowerInvariant();

                var Dominio = ConfigTipo;

                if (ConfigTipo.Contains(","))
                {
                    var Dominios = ConfigTipo.Split(",");
                    if (Dominios.SafeCount() > 0)
                    {
                        Dominio = Dominios.FirstOrDefault(x => x.Trim().ToLowerInvariant().Equals(Origem));
                    }
                } else
                {
                    if (!Dominio.Trim().ToLowerInvariant().Equals(Origem))
                    {
                        Dominio = null;
                    }
                }

                if (!Dominio.IsNullOrEmpty())
                {
                    Context.Response.Headers.Remove("Access-Control-Allow-Origin");
                    Context.Response.Headers.Append("Access-Control-Allow-Origin", Context.Request.Headers.Origin.ToString());
                    Context.Response.Headers.Append("Cors-Control", "Domain Allow");
                    AddCorsHeadersAdicionais(Context);
                } else
                {
                    Context.Response.Headers.Append("Cors-Control", "Prohibited");
                }



            }


            if (!Context.Request.Method.Equals("options", StringComparison.OrdinalIgnoreCase))
            {
                await _Next(Context);
                return;
            }

            Context.Response.StatusCode = 204;
        }

        private void AddCorsHeadersAdicionais(HttpContext Context)
        {
            Context.Response.Headers.Append("Access-Control-Allow-Credentials", "true");
            Context.Response.Headers.Append("Access-Control-Allow-Methods", "GET,HEAD,OPTIONS,POST,PUT,PATCH,DELETE");
            Context.Response.Headers.Append("Access-Control-Allow-Headers", "*");
        }
    }
}

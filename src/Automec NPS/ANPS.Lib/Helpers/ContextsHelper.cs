using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Pnukee.Framework.Net;

namespace ANPS.Lib.Helpers
{
    public static class ContextsHelper
    {
        public static string ObterTrackID(HttpContext Ctx)
        {
            //Se não obtiver no request, tenta obter do contexto adicionado pelo serilog
            //Se o serilog não tiver registrado ainda, então registra.
            if (Ctx.Items.TryGetValue(Globals.Constants.TRACKID_HEADER_NAME, out var Item)) return Item.ToString();

            var Header = Ctx.Request.Headers.FirstOrDefault(X => X.Key.Equals(Globals.Constants.TRACKID_HEADER_NAME, StringComparison.OrdinalIgnoreCase));
            if (!Header.Equals(default(KeyValuePair<string, StringValues>)))
            {
                if (!StringValues.IsNullOrEmpty(Header.Value) && Header.Value.Count > 0)
                {
                    string Ret = null;

                    if (Header.Value.Count > 1)
                    {
                        Ret = Header.Value.FirstOrDefault(x => !x.IsNullOrEmpty());
                    } else
                    {
                        Ret = Header.Value.ToString();
                    }

                    if (!Ret.IsNullOrEmpty()) return Ret;
                }
            }

            return null;
        }
    }
}

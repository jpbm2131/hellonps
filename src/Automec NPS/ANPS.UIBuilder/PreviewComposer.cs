using ANPS.Lib.Extensoes;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.UIBuilder
{
    public static class PreviewComposer
    {
        public static async Task<RetornoDeOperacao<string>> CriarPreview(string JsonDados, INPSUIStore Storer)
        {

            if (string.IsNullOrWhiteSpace(JsonDados)) return new RetornoDeOperacao<string>(new InvalidOperationException("Os dados de preview não foram informados"));

            JToken JDados;
            try
            {
                JDados = JObject.Parse(JsonDados);
            } catch (Exception Ex)
            {
                return new RetornoDeOperacao<string>(new InvalidOperationException("Os dados de preview não são válidos", Ex));
            }

            var CompRet = ComposersChainManager.ObterPreviewComposer(JDados, Storer);
            if (!CompRet) return CompRet.To<string>();

            return await CompRet.Retorno.ComporPreview(JDados).IgnoreCtx();

        }

    }
}

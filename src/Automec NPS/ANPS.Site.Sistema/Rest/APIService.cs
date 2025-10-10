using ANPS.Lib.Extensoes;
using Newtonsoft.Json;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;
using Serilog;

namespace ANPS.Site.Sistema.Rest;

public class APIService : RestAPIBase
{
    public APIService(Configs.Configs Configs, ILogger Logger) : base(Configs.API, Logger)
    {

    }

    public async Task<RetornoDeOperacao<string>> GetAsync(string EndPoint, string Token)
    {
        return await RequestAsync(HttpGetMetodos.GET, EndPoint, Token).IgnoreCtx();
    }
    public async Task<RetornoDeOperacao<string>> DeleteAsync(string EndPoint, string Token)
    {
        return await RequestAsync(HttpGetMetodos.DELETE, EndPoint, Token).IgnoreCtx();
    }
    public async Task<RetornoDeOperacao<string>> SendJson(HttpPostMetodos Metodo, string EndPoint, string Json, string Token)
    {
        var RI = new JsonRequestInfo(MapEndPoint(EndPoint), Metodo, Json);
        return await DoPostAsync(RI, Token).IgnoreCtx();
    }

    public async Task<RetornoDeOperacao<T>> GetAsync<T>(string EndPoint, string Token, params JsonConverter[] JsonConverters) where T : class
    {

        var Retorno = await RequestAsync(HttpGetMetodos.GET, EndPoint, Token).IgnoreCtx();
        if (!Retorno)
        {
            var Ret = ValidarSchemaErro(Retorno.Exception);
            if (!Ret) return Retorno.To<T>();

            return ParseAPIDataError<T>(Retorno.Exception);
        }

        var RetVal = ValidarSchemaAPI(Retorno.Retorno);
        if (!RetVal) RetVal.ToRetornoDeOperacaoException<T>();


        return ParseAPIData<T>(Retorno.Retorno, JsonConverters);
    }

    public async Task<RetornoDeOperacao<T>> SendJson<T>(HttpPostMetodos Metodo, string EndPoint, string Json, string Token, params JsonConverter[] JsonConverters) where T : class
    {

        if (Json.IsNullOrEmpty()) Json = "{}";
        var RI = new JsonRequestInfo(MapEndPoint(EndPoint), Metodo, Json);
        var Retorno = await DoPostAsync(RI, Token).IgnoreCtx();


        if (!Retorno)
        {
            var Ret = ValidarSchemaErro(Retorno.Exception);
            if (!Ret) return Ret.ToRetornoDeOperacaoException<T>();

            return ParseAPIDataError<T>(Retorno.Exception);
        }

        var RetVal = ValidarSchemaAPI(Retorno.Retorno);
        if (!RetVal) RetVal.ToRetornoDeOperacaoException<T>();


        return ParseAPIData<T>(Retorno.Retorno, JsonConverters);


    }
    public async Task<RetornoDeOperacao<string>> SendJson(HttpPostMetodos Metodo, string EndPoint, object Objeto, string Token)
    {
        var Json = JsonConvert.SerializeObject(Objeto);
        return await SendJson(Metodo, EndPoint, Json, Token).IgnoreCtx();
    }

    public async Task<RetornoDeOperacao<string>> SendForm(HttpPostMetodos Metodo, string EndPoint, Dictionary<string, string> FormData, string Token, bool UseMultipart = true)
    {

        var RI = new FormDataRequestInfo(MapEndPoint(EndPoint), Metodo, UseMultipart);
        FormData?.ForIn(x => RI.PostData.Add(x.Key, x.Value));

        return await DoPostAsync(RI, Token).IgnoreCtx();

    }
    public async Task<RetornoDeOperacao<string>> SendRaw(HttpPostMetodos Metodo, string EndPoint, string Body, string Token)
    {

        var RI = new RawDataRequestInfo(MapEndPoint(EndPoint), Metodo, Body);
        return await DoPostAsync(RI, Token).IgnoreCtx();

    }
    public async Task<RetornoDeOperacao<string>> SendBin(HttpPostMetodos Metodo, string EndPoint, Dictionary<string, string> FormData, IEnumerable<PostBinFormItem> BinData, string Token)
    {

        var RI = new FormDataRequestInfo(MapEndPoint(EndPoint), Metodo, true);

        FormData?.ForIn(x => RI.PostData.Add(x.Key, x.Value));
        BinData?.ForIn(x => RI.BinDataItens.Add(x));

        return await DoPostAsync(RI, Token).IgnoreCtx();

    }
}
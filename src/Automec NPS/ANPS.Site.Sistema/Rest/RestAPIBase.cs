using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Site.Sistema.Configs;
using HttpClientToCurl;
using Json.Schema;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Web;
using Serilog;

namespace ANPS.Site.Sistema.Rest
{
    public abstract class RestAPIBase
    {
        private readonly string _JSchemaErro;

        private readonly string _JSchema;
        // private readonly string _JSchema;

        protected Uri APIUrlBase { get; }
        public ILogger Log { get; }

        protected RestAPIBase(APIConfigs Configs, ILogger Logger)
        {
            this.APIUrlBase = Configs.APIPublicaUrlBase ?? throw new ArgumentNullException(nameof(APIUrlBase));
            this.Log = Logger.CriarContexto(this.GetType());

            _JSchemaErro = Encoding.UTF8.GetString(Properties.Resources.ProtoSchemaErro);
            _JSchema = Encoding.UTF8.GetString(Properties.Resources.ProtoSchema);

        }
        protected async Task<RetornoDeOperacao<string>> RequestAsync(HttpGetMetodos Metodo, string EndPoint, string Token)
        {

            var FinalEndPoint = this.MapEndPoint(EndPoint);


            // ReSharper disable once InconsistentNaming
            var RI = new RequestInfo(FinalEndPoint, Metodo)
            {
                OnPostRequest = this.GerarCurl
            };

            var TrackID = Guid.NewGuid().ToString();
            RI.Headers.Add(Globals.Constants.TRACKID_HEADER_NAME, TrackID);

            if (!Token.IsNullOrEmpty())
            {
                RI.Headers.Add("Authorization", "token " + Token);
            }

            Log
                .AddVar("TrackID", TrackID)
                .AddVar("Url", RI.URL)
                .AddVar("Methodo", RI.Metodo)
                .AddVar("Headers", RI.Headers)
                .Information($"Requisitando: {FinalEndPoint}");

            var ST = new Stopwatch();
            ST.Start();

            RetornoDeOperacao<string> Ret;

            if (Metodo == HttpGetMetodos.DELETE)
            {
                Ret = await FinalEndPoint.DeleteAsync(RI).IgnoreCtx();
            }
            else
            {
                Ret = await FinalEndPoint.GetAsync(RI).IgnoreCtx();
            }


            ST.Stop();

            if (!Ret)
            {
                Log.AddVar("TrackID", TrackID)
                    .AddVar("Elapsed ", ST.Elapsed.TotalMilliseconds.ToNumeralString() + " ms")
                    .Error(Ret.Exception, "Erro ocorrido consumindo o Endpoint {EndPoint}", FinalEndPoint.ToString());
            }
            else
            {
                Log.AddVar("TrackID", TrackID)
                    .AddVar("Elapsed ", ST.Elapsed.TotalMilliseconds.ToNumeralString() + " ms")
                    .AddVar("Retorno", Ret.Retorno)
                    .Information("Resposta do endpoint: {EndPoint} obtida com sucesso", FinalEndPoint.ToString());
            }

            return Ret;
        }

        private void GerarCurl(HttpClient HttpClient, HttpRequestMessage Request, HttpResponseMessage Response)
        {

            if (!Response.IsSuccessStatusCode)
            {
                Log.AddVar("Curl", HttpClient.GenerateCurlInString(Request, (X) =>
                {
                    X.EnableCompression = true;
                    X.NeedAddDefaultHeaders = true;
                })).Debug("*** CURL REQUEST COM ERRO!");
            }

        }


        // ReSharper disable once InconsistentNaming
        protected async Task<RetornoDeOperacao<string>> DoPostAsync(IPostRequestInfo RI, string Token)
        {

            if (!Token.IsNullOrEmpty()) ((RequestInfo)RI).Headers.Add("Authorization", "token " + Token);

            // ReSharper disable once InconsistentNaming
            var RIObj = (RequestInfo)RI;

            //RIObj.Timeout = 250000;
            var TrackID = Guid.NewGuid().ToString();
            ((RequestInfo)RI).Headers.Add(Globals.Constants.TRACKID_HEADER_NAME, TrackID);

            Log
                .AddVar("TrackID", TrackID)
                .AddVar("Url", RIObj.URL)
                .AddVar("Methodo", RIObj.Metodo)
                .AddVar("Headers", RIObj.Headers)
                .Information($"Requisitando: {RIObj.URL}");

            var ST = new Stopwatch();
            ST.Start();

            var Ret = await RIObj.URL.PostAsync(RI).IgnoreCtx();

            ST.Stop();

            if (!Ret)
            {
                Log.AddVar("TrackID", TrackID)
                    .AddVar("Elapsed ", ST.Elapsed.TotalMilliseconds.ToNumeralString() + " ms")
                    .Error(Ret.Exception, "Erro ocorrido consumindo o Endpoint {EndPoint}", RIObj.URL.ToString());
            }
            else
            {
                Log.AddVar("TrackID", TrackID)
                    .AddVar("Elapsed ", ST.Elapsed.TotalMilliseconds.ToNumeralString() + " ms")
                    .AddVar("Retorno", Ret.Retorno)
                    .Information("Resposta do endpoint: {EndPoint} obtida com sucesso", RIObj.URL.ToString());
            }

            return Ret;

        }
        public Uri MapEndPoint(string EndPoint)
        {
            if (string.IsNullOrWhiteSpace(EndPoint)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(EndPoint));

            var Base = this.APIUrlBase.ToString();


            if (Base.EndsWith("/"))
            {
                Base = Base.InverseRemove(0);
            }

            if (!EndPoint.StartsWith("/"))
            {
                EndPoint = "/" + EndPoint;
            }

            return new Uri(Base + EndPoint);

        }

        public RetOk ValidarSchemaAPI(string JsonData)
        {
            var JsonSchema = Json.Schema.JsonSchema.FromText(_JSchema);
            var Result = JsonSchema.Evaluate(JsonNode.Parse(JsonData));
            if (!Result.IsValid)
            {
                Log.AddVar("JsonData", JsonData).AddVar("Erros", Result.Errors).Error("A resposta da API não corresponde ao protocolo da aplicação");
            }

            return Result.IsValid ? new RetOk() : new RetOk(new APIProtoException(Result.Errors));
        }

        public RetOk ValidarSchemaErro(Exception Exception)
        {
            var REx = Exception as RequestException;
            if (REx is null)
            {
                var RequestEx = Exception.InnerException;

                while (RequestEx is not null)
                {

                    if (RequestEx is RequestException Ex)
                    {
                        REx = Ex;
                        break;
                    }
                    RequestEx = RequestEx.InnerException;
                }


                return new RetOk(new APPException("Erro não esperado no request do endpoint da API", Exception));

            }

            var JsonData = REx.RespostaDeErro;
            if (JsonData.IsNullOrEmpty()) return new RetOk(new APPException("A resposta de erro da API não retornou nenhuma informação", Exception));

            EvaluationResults Result = null;

            try
            {


                var JsonSchema = Json.Schema.JsonSchema.FromText(_JSchemaErro);
                Result = JsonSchema.Evaluate(JsonNode.Parse(JsonData));
                if (!Result.IsValid)
                {
                    Log.AddVar("JsonData", JsonData).AddVar("Erros", Result.Errors).Error("A resposta de erro da API não corresponde ao protocolo da aplicação");
                }
            }
            catch (Exception Ex)
            {
                Log.AddVar("JsonData", JsonData).Error(Ex, "Não foi possível validar o Schema de resposta");
            }


            return (Result is not null && Result.IsValid) ? new RetOk() : new RetOk(new APIProtoException(Result?.Errors, Exception));

        }

        public RetornoDeOperacao<TR> ParseAPIDataError<TR>(Exception RestException) where TR : class
        {
            var REx = RestException as RequestException;
            if (REx is null)
            {
                var RequestEx = REx.InnerException;

                while (RequestEx is not null)
                {
                    if (RequestEx is RequestException) break;
                    RequestEx = RequestEx.InnerException;
                }


                return new RetornoDeOperacao<TR>(new APPException("Erro não esperado no request do endpoint da API", RestException));

            }

            var JsonData = REx.RespostaDeErro;
            if (JsonData.IsNullOrEmpty()) return new RetornoDeOperacao<TR>(new APPException("A resposta de erro da API não retornou nenhuma informação", RestException));


            var J = JObject.Parse(REx.RespostaDeErro);

            if (J["payload"] is not null)
            {
                var Status = REx.Status;
                var TrackID = J.Value<string>("trackID");
                var ErroCode = J.Value<int>("codigo");
                var Erro = J.Value<string>("erro");

                return new RetornoDeOperacao<TR>(new APIRequestErroException(Status, ErroCode, TrackID, Erro, RestException));
            }

            var ExErroCode = J.Value<int?>("errorCode") ?? 500;
            var ExTrackID = J.Value<string>("trackID") ?? Guid.Empty.ToString();

            return new RetornoDeOperacao<TR>(new APIRequestErroException(REx.Status, ExErroCode, ExTrackID, J["title"].Value<string>(), REx));
        }

        public virtual RetornoDeOperacao<TR> ParseAPIData<TR>(string StrData, params JsonConverter[] JsonConverters) where TR : class
        {
            try
            {
                var J = JToken.Parse(StrData);
                if (J["payload"].Type == JTokenType.Null) return RetornoDeOperacao<TR>.ObterRetornoNulo();

                var Serializer = new JsonSerializer();

                if (JsonConverters.SafeCount() > 0) JsonConverters.ForIn(Serializer.Converters.Add);

                var Ret = J["payload"].ToObject<TR>(Serializer);

                // var Ret = JsonConvert.DeserializeObject<TR>(J["payload"].ToObject<TR>().ToString(), JsonConverters ?? []);

                return new RetornoDeOperacao<TR>(Ret);

            }
            catch (Exception Ex)
            {
                return new RetornoDeOperacao<TR>(Log.AddVar("Json", StrData).ToErrorException(new APIDesserializacaoException(new ParseException("Ocorreu um erro desserializando o payload da API", StrData, Ex))));
            }

        }
    }
}

using ANPS.Lib.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Lib.Rest
{

    public class Protocolo<T> : IProtocolo<T>, IActionResult where T : class
    {
        private readonly ErrorModel _ErroInfo;
        private readonly int _Status;


        public Protocolo(T Model, int Status, int Versao = 1)
        {
            _Status = Status;

            ConfirmarStatusOk(Status);

            this.Version = Versao;
            this.Payload = ExtrairModel(Model);
            this.Success = true;

        }

        private T ExtrairModel(T Model)
        {
            if (Model is null) return null;

            if (Model is IObjetoDinamico MObjDin)
            {
                if (Model is Dictionary<string, object> DicModel)
                {

                    if (DicModel.Count == 1 && DicModel.Keys.First() == string.Empty)
                    {

                        this.RealModel = DicModel.Values.First();
                        return Model;
                    }

                }
            }

            return Model;

        }

        protected Protocolo(ErrorModel ErroInfo, int Status, int Versao)
        {
            _ErroInfo = ErroInfo ?? throw new ArgumentNullException(nameof(ErroInfo));

            this.Version = Versao;
            ConfirmarStatusErro(Status);

            _Status = Status;
        }

        private Protocolo(int Status, T Model, int Versao)
        {
            _Status = Status;

            ConfirmarStatusErro(Status);

            this.Version = Versao;
            this.Payload = Model;
            this.Success = false;
        }

        private void ConfirmarStatusErro(int Status)
        {
            if (Status < 400) throw new InvalidOperationException("Apenas status de erros são aceitos neste construtor");
        }

        private void ConfirmarStatusOk(int Status)
        {
            if (Status >= 400) throw new InvalidOperationException("Apenas status que não sejam erros são aceitos neste construtor");
        }



        public string Proto => "PNKProto";
        public int Version { get; }
        public bool Success { get; }

        [JsonIgnoreSeNull]
        [JsonIgnoreCondicional("RealModel")]
        public T Payload { get; }

        [JsonIgnoreSeNull]
        internal object RealModel { get; set; }

        /*
         * {
         *  "proto":"SDProto",
         *  "version":"1.0,
         *  "success":true,
         *  "payload":{}
         * }
         */

        #region Implementation of IActionResult

        public Task ExecuteResultAsync(ActionContext Context)
        {
            if (this.Success)
            {


                var Serializer = new JsonSerializer()
                {
                    ContractResolver = new ResponseContractResolver()
                };

                var Json = JObject.FromObject(this, Serializer);

                Context.HttpContext.Response.StatusCode = this._Status;
                Context.HttpContext.Response.ContentType = "application/json";

                return Context.HttpContext.Response.WriteAsync(Json.ToString());

            }

            return ResponseErro(Context);


        }

        private Task ResponseErro(ActionContext Context)
        {

            var TrackID = ContextsHelper.ObterTrackID(Context.HttpContext);
            if (!TrackID.IsNullOrEmpty())
            {
                var PropNome = ContextsHelper.TRACKID_HEADER_NAME.Replace("X-", "", StringComparison.OrdinalIgnoreCase);
                PropNome = PropNome.Replace("FT-", "", StringComparison.OrdinalIgnoreCase);
                PropNome = char.ToLower(PropNome[0]) + PropNome.Substring(1);

                _ErroInfo.Extensoes.Add(PropNome, TrackID);
            }

            var RFC = new RFC7807ErrorModel();
            RFC.Assign(_ErroInfo, false);

            foreach (KeyValuePair<string, object> Extensao in _ErroInfo.Extensoes)
            {
                RFC.Extensions.Add(Extensao.Key, Extensao.Value);
            }

            if (_ErroInfo.ErrorCode > 0)
            {
                RFC.Extensions.Add("errorCode", _ErroInfo.ErrorCode);
            }

            RFC.Instance = Context.HttpContext.Request.Path;

            RFC.Status = _Status;

            var Serializer = new JsonSerializer()
            {
                ContractResolver = new ResponseContractResolver()
            };

            var Json = JObject.FromObject(RFC, Serializer);

            Context.HttpContext.Response.StatusCode = _Status;
            Context.HttpContext.Response.ContentType = "application/problem-json";

            return Context.HttpContext.Response.WriteAsync(Json.ToString());


        }

        #endregion
    }
}

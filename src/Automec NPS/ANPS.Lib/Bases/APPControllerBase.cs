using ANPS.Globals.Erros;
using ANPS.Lib.Attributes;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Loggers;
using ANPS.Lib.Rest;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;
using Serilog;

namespace ANPS.Lib.Bases
{
    [APPController]
    public abstract class APPControllerBase : Controller
    {
        protected APPControllerBase(ILogger Logger)
        {
            this.Log = Logger.CriarContexto(this.GetType());
        }

        public string CurRequestPath { get; internal set; }
        public string CurTrackID { get; internal set; }

        protected ILogger Log { get; }

        #region "Responses"

        protected Task<IProtocolo<T>> ResponseCriado<T>(T PayloadModel, int Versao = 1) where T : class
        {
            return Task.FromResult((IProtocolo<T>)new Protocolo<T>(PayloadModel, StatusCodes.Status201Created, Versao));
        }

        protected Task<IProtocolo<T>> ResponseOk<T>(T PayloadModel, int Versao = 1) where T : class
        {
            return Task.FromResult((IProtocolo<T>)new Protocolo<T>(PayloadModel, StatusCodes.Status200OK, Versao));
        }

        protected Task<IProtocolo<T>> ResponseErro<T>(string UIMensagem, Exception Exception) where T : class
        {
            return ResponseErro<T>(Exception, UIMensagem: UIMensagem);
        }


        protected Task<IProtocolo<T>> ResponseErro<T>(Exception Exception, int Codigo = 0, int OverrideStatus = 0, int Versao = 1, string UIMensagem = null) where T : class
        {
            var Model = new ErrorModel()
            {
                Titulo = Exception.Message
            };


            if (Exception is IRFC7807Exception RFCEx)
            {
                if (RFCEx.Extensoes.SafeAny())
                {
                    foreach (KeyValuePair<string, object> Extensao in RFCEx.Extensoes)
                    {
                        Model.Extensoes.Add(Extensao.Key, Extensao.Value);
                    }
                }

                Model.Titulo = RFCEx.Titulo;
                Model.Detalhes = RFCEx.Detalhes;
                Model.Status = RFCEx.Status;
                Model.Type = RFCEx.UrlInfoErro;
            }

            if (Exception is ICodeException { ErroCode: > 0 } CodeEx)
            {
                Model.ErrorCode = CodeEx.ErroCode;
            }

            if (!UIMensagem.IsNullOrEmpty())
            {
                Model.Extensoes.Add("uIMensagem", UIMensagem);

            } else if (Exception is IUMensagemContainer UIMsgEx)
            {
                if (!UIMsgEx.UIMensagem.IsNullOrEmpty())
                {
                    Model.Extensoes.Add("uIMensagem", UIMsgEx.UIMensagem);
                }
            }

            if (OverrideStatus > 0)
            {
                Model.Status = OverrideStatus;
            } else
            {
                if (Model.Status == 0 && Exception is IStatusedException StEx)
                {
                    Model.Status = (StEx.HttpStatus > 0) ? StEx.HttpStatus : 500;
                } else if (Model.Status == 0)
                {
                    Model.Status = 500;
                }
            }



            if (Exception == null) throw new ArgumentNullException(nameof(Exception));
            return Task.FromResult((IProtocolo<T>)new ProtocoloError<T>(Model, Versao));
        }

        #endregion
    }



}

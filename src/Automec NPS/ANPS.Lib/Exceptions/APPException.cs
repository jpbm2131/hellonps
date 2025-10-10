using ANPS.Globals.Erros;
using ANPS.Lib.Rest;

namespace ANPS.Lib.Exceptions
{
    public class APPException : Exception, IUMensagemContainer, IStatusedException, IRFC7807Exception, ICodeException
    {
        public APPException(string Message, Exception InnerException = null, string UIMensagem = null, int HttpStatus = 500, int ErroCode = 0, string Detalhes = null, string UrlInfoErro = null, Dictionary<string, object> Extensoes = null) : base(Message, InnerException)
        {
            this.UIMensagem = UIMensagem;
            this.HttpStatus = HttpStatus;
            this.Detalhes = Detalhes;
            this.Extensoes = Extensoes;
            this.UrlInfoErro = UrlInfoErro;
            this.ErroCode = ErroCode;

        }
        public APPException(IErrorInfo ErroInfo, string UIMensagem = null, Exception InnerException = null) : this(ErroInfo.Titulo, InnerException, UIMensagem, ErroInfo.HttpStatus, ErroInfo.Codigo, ErroInfo.Detalhes, ErroInfo.ErroInfoEndPoint?.ToString(), null)
        {

        }

        public APPException(int ErroCodigo, string UIMensagem = null, Exception InnerException = null) : this(new ErroInfo(ErroCodigo))
        {

        }


        #region Implementation of IUMensagemContainer

        public string UIMensagem { get; }
        #endregion

        #region Implementation of IStatusedException

        public int HttpStatus { get; }
        public string Titulo => this.Message;
        public string Detalhes { get; }
        public int Status => this.HttpStatus;
        public string UrlInfoErro { get; }
        public Dictionary<string, object> Extensoes { get; }

        #endregion

        #region Implementation of ICodeException

        public int ErroCode { get; }

        #endregion
    }

}

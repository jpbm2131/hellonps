using Pnukee.Framework.Net;

namespace ANPS.Site.Sistema.Rest
{
    public class APIRequestErroException : Exception
    {
        public APIRequestErroException(int HttpStatus, int ErrorCode, string TrackID, string Mensagem, Exception InnerException) : base(Mensagem, InnerException)
        {
            this.HttpStatus = HttpStatus;
            this.ErrorCode = ErrorCode;
            this.TrackID = TrackID;
        }

        protected APIRequestErroException(string Mensagem, Exception InnerException) : base(Mensagem, InnerException)
        {
        }

        public int HttpStatus { get; }
        public int ErrorCode { get; }
        public string TrackID { get; }
        public bool EhErroDeDesserializacao { get; protected set; }
        public bool EhErroNaoEsperado => this.EhErroDeDesserializacao || (this.InnerException is not null && (this.HttpStatus == 0 && this.ErrorCode == 0 && this.TrackID.IsNullOrEmpty()));
    }



    /// <summary>
    /// O propósito dessa exception é registrar um erro não especificado pela API e de serialização,
    /// Deve ser usado APENAS PARA ERRO DE DESSERIALIZAÇÂO DO MODEL
    /// </summary>
    public class APIDesserializacaoException : APIDefaultException
    {
        public APIDesserializacaoException(Exception InnerException) : base("Ocorreu um erro na desserialização do model. Consulte a InnerException para detalhes", InnerException)
        {
            EhErroDeDesserializacao = true;
        }
    }

    /// <summary>
    /// O propósito dessa exception é registrar um erro não especificado pela API,
    /// por exemplo no caso de não haver rede, a exception é emitida por exemplo.
    /// Trata-se da requisição, porém não é necessáriamente um erro de API
    /// </summary>
    public class APIDefaultException : APIRequestErroException
    {
        public APIDefaultException(string Mensagem, Exception InnerException) : base(Mensagem, InnerException)
        {
        }
    }

}

using ANPS.Lib.Exceptions;

namespace ANPS.Sistema.Sessao
{
    public class SessaoException : APPException
    {
        public SessaoException(string Message) : this(Message, null)
        {
        }
        public SessaoException(string Message, Exception InnerException, string UIMensagem = null) : base(Message, InnerException, UIMensagem, 401)
        {
        }


    }

}

namespace ANPS.Lib.Exceptions
{
    public class NotFoundException : APPException
    {
        public NotFoundException(string Message) : base(Message)
        {
        }

        public NotFoundException(string Message, Exception InnerException, string UIMensagem = null, int HttpStatus = 404) : base(Message, InnerException, UIMensagem, HttpStatus)
        {
        }

    }
}

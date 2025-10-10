namespace ANPS.Lib.Exceptions
{
    public class BadRequestException : APPException
    {
        public BadRequestException(string Message) : base(Message)
        {
        }

        public BadRequestException(string Message, Exception InnerException, string UIMensagem = null, int HttpStatus = 400) : base(Message, InnerException, UIMensagem, HttpStatus)
        {
        }
    }

}

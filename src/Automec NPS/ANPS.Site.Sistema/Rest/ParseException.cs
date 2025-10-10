namespace ANPS.Site.Sistema.Rest
{
    public class ParseException : Exception
    {


        public ParseException(string Message, string ParseData) : base(Message)
        {
            this.ParseData = ParseData;
        }

        public ParseException(string Message, string ParseData, Exception InnerException) : base(Message, InnerException)
        {
            this.ParseData = ParseData;
        }

        public string ParseData { get; }
    }
}

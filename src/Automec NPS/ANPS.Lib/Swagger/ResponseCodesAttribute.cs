namespace ANPS.Lib.Swagger
{
    public class ResponseCodesAttribute<T> : Attribute, IResponseCodeAttribute
    {
        public int[] ResponseCodes { get; }

        public ResponseCodesAttribute(params int[] ResponseCodes)
        {
            this.ResponseCodes = ResponseCodes;
        }

    }

    public interface IResponseCodeAttribute
    {
        int[] ResponseCodes { get; }
    }
}

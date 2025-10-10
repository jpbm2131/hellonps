using Microsoft.Extensions.Primitives;

namespace ANPS.Lib.Rest
{
    public class ErrorModel7807 : IRFC7807
    {
        public ErrorModel7807(StringValues Erros, int Code, string Title, string Detail)
        {
            if (Erros.Count == 0) throw new ArgumentException("Os erros devem ser especificados.", nameof(Erros));

            this.Detail = Detail ?? throw new ArgumentNullException(nameof(Detail));
            this.Title = Title ?? throw new ArgumentNullException(nameof(Title));

            this.Errors = Erros;
        }

        #region Implementation of IRFC7807

        public string Title { get; }
        public string Detail { get; }
        public object Errors { get; }

        #endregion
    }
}

using ANPS.Globals.Erros;
using ANPS.Lib.Exceptions;

namespace ANPS.Site.Sistema.Rest
{
    public class APIProtoException : APPException
    {
        public IReadOnlyDictionary<string, string> SchemaErros { get; }

        public APIProtoException(IReadOnlyDictionary<string, string> SchemaErros) : base(SiteErros.API_PROTO_ERRO)
        {
            this.SchemaErros = SchemaErros;
        }
        public APIProtoException(IReadOnlyDictionary<string, string> SchemaErros, Exception InnerException) : base(SiteErros.API_PROTO_ERRO, InnerException: InnerException)
        {
            this.SchemaErros = SchemaErros;
        }
    }
}

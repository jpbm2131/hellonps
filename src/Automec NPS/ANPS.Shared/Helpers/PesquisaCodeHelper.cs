using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Shared.Helpers
{
    public static class PesquisaCodeHelper
    {

        public static string GerarCodigo(int PesquisaID)
        {

            //Obtem o MD5 da pesquisaid
            var MD5 = Crypto.MD5HashByteString(PesquisaID.ToString());

            //inverte os caracteres e obtem os 4 primeiros (Após inversão)
            var SCode = new string(MD5.Reverse().Take(4).ToArray());

            //Splita em 2;
            var Ini = SCode[..2];
            var Fim = SCode[2..];

            //Concatena o ID no meio dos códigos
            return (Ini + PesquisaID + Fim).ToUpperInvariant();

        }

        public static bool ValidarCodigoDePesquisa(string Codigo)
        {

            if (!PreValidarCodigo(Codigo)) return false;

            var StrID = Codigo[2..][..^2];

            return GerarCodigo(Convert.ToInt32(StrID)).Equals(Codigo, StringComparison.CurrentCultureIgnoreCase);

        }

        public static int ObterPesquisaID(string Codigo)
        {
            if (!ValidarCodigoDePesquisa(Codigo)) throw new InvalidOperationException("Código inválido");
            return Convert.ToInt32(Codigo[2..][..^2]);
        }

        private static bool PreValidarCodigo(string Codigo)
        {
            Codigo = Codigo.Trim().Replace(" ", "");

            //Valida len 
            if (Codigo.Trim().Length < 5) return false;

            var StrID = Codigo[2..][..^2];
            return (StrID.IsNumeric());
        }

    }
}

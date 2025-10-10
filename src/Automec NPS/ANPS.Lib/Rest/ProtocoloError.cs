namespace ANPS.Lib.Rest
{
    public class ProtocoloError<T> : Protocolo<T> where T : class
    {
        public ProtocoloError(ErrorModel ErroInfo, int Versao = 1) : base(ErroInfo, ErroInfo.Status, Versao)
        {
        }
    }
}

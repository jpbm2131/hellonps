using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class DataComposer : DataPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public DataComposer()
        {
        }

        #endregion

        #region Implementation of IEtapaUIComposer

        public string CriarHtmlDaEtapa(int EtapaIndex, JObject JDados)
        {
            return base.CriarConteudoHtml(JDados, EtapaIndex).Retorno;
        }

        #endregion
    }
}

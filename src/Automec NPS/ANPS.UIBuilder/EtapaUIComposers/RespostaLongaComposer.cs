using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class RespostaLongaComposer : RespostaLongaPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public RespostaLongaComposer()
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

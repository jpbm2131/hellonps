using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class EscolhaMultiplaComposer : EscolhaMultiplaPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public EscolhaMultiplaComposer()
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

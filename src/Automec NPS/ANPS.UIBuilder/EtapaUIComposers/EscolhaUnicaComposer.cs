using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class EscolhaUnicaComposer : EscolhaUnicaPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public EscolhaUnicaComposer()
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

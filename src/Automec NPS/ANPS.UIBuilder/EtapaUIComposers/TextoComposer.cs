using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class TextoComposer : TextoPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public TextoComposer()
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

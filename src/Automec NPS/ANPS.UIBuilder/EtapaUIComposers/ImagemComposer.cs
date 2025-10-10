using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class ImagemComposer : ImagemPrwComposer, IEtapaUIComposer
    {
        public ImagemComposer()
        {
        }


        #region Implementation of IEtapaUIComposer

        public string CriarHtmlDaEtapa(int EtapaIndex, JObject JDados)
        {
            return base.CriarConteudoHtml(JDados, EtapaIndex).Retorno;
        }

        #endregion
    }
}

using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class RespostaCurtaComposer : RespostaCurtaPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public RespostaCurtaComposer()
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

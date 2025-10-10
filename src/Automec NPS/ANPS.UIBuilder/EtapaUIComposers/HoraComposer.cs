using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class HoraComposer : HoraPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public HoraComposer()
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

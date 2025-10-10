using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder
{
    internal class ClassificacaoComposer : ClassificacaoPrwComposer, IEtapaUIComposer
    {
        #region Implementation of IPreviewComposer

        public ClassificacaoComposer() : base()
        {
        }

        #endregion

        public string CriarHtmlDaEtapa(int EtapaIndex, JObject JDados)
        {

            return base.CriarConteudoHtml(JDados, EtapaIndex).Retorno;

        }



    }
}

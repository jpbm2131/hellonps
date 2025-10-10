namespace ANPS.Site.Core.Models.NPS
{
    public class NPSUIData
    {

        public PesquisaInfo Pesquisa { get; set; }
        public string HtmlEtapas { get; set; }

    }

    public class PesquisaInfo
    {
        public int RegistroID { get; set; }
        public string Logo { get; set; }
        public string LogoMime { get; set; }
        public string TextoRodape { get; set; }
    }
}

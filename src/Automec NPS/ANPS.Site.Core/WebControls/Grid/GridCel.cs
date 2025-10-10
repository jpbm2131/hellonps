using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public class GridCel : WebControl
    {
        private bool _EhTh;
        private Alinhamento _Alinhamento;

        public bool EhTH
        {
            get => _EhTh;
            set
            {
                this.TagName = value ? "th" : "td";
                _EhTh = value;
            }
        }

        public int Span { get; set; }

        public GridCel() : base("td")
        {

        }
        public GridCel(string Caption, Alinhamento Alinhamento = Alinhamento.ESQUERDA, string CssClass = null) : base("td", CriarAlinhamento(Alinhamento, CssClass))
        {
            this.InserirTexto(Caption);
            _Alinhamento = Alinhamento;
        }

        public Alinhamento Alinhamento
        {
            get => _Alinhamento;
            set
            {
                CriarAlinhamento(value, null);
                _Alinhamento = value;
            }
        }

        private static string CriarAlinhamento(Alinhamento Alinhamento, string CssClass)
        {
            var Ret = string.Empty;

            if (Alinhamento == Alinhamento.CENTRO)
            {
                Ret = "text-center";
            } else if (Alinhamento == Alinhamento.DIREITA)
            {
                Ret = "text-end";
            }

            if (!CssClass.IsNullOrEmpty())
            {
                Ret = CssClass + " " + Ret;
            }

            return Ret;

        }
        public GridCel(WebControl[] Controls, Alinhamento Alinhamento = Alinhamento.ESQUERDA, string CssClass = null) : base("td", CriarAlinhamento(Alinhamento, CssClass))
        {
            this.Controls.AddRange(Controls);
            _Alinhamento = Alinhamento;
        }

        public GridCel(WebControl Control, Alinhamento Alinhamento = Alinhamento.ESQUERDA, string CssClass = null) : base("td", CriarAlinhamento(Alinhamento, CssClass))
        {
            this.Controls.Add(Control);
            _Alinhamento = Alinhamento;
        }

        protected override void ContruirComponente()
        {

            if (Span > 0)
            {
                this.AddAttribute(new TagAttribute("colspan", Span.ToString()));
            }

        }
    }
}

using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public class GridRow : WebControl
    {
        public GridRow(params string[] RowsCelsCaptions) : base("tr")
        {
            if (RowsCelsCaptions.Length == 0) throw new ArgumentException("Value cannot be an empty collection.", nameof(RowsCelsCaptions));
            this.Celulas = RowsCelsCaptions.Select(this.ParseCaption).ToArray();
        }

        public GridCel[] Celulas { get; set; }


        private GridCel ParseCaption(string CaptionTemplate)
        {
            if (CaptionTemplate.EndsWith(":c", StringComparison.OrdinalIgnoreCase))
            {
                return new GridCel(CaptionTemplate.InverseRemove(0, 2), Alinhamento.CENTRO);
            }

            if (CaptionTemplate.EndsWith(":r", StringComparison.OrdinalIgnoreCase))
            {
                return new GridCel(CaptionTemplate.InverseRemove(0, 2), Alinhamento.DIREITA);
            }

            if (CaptionTemplate.EndsWith(":l", StringComparison.OrdinalIgnoreCase))
            {
                return new GridCel(CaptionTemplate.InverseRemove(0, 2), Alinhamento.ESQUERDA);
            }

            return new GridCel(CaptionTemplate);
        }
        public GridRow(params GridCel[] Celulas) : base("tr")
        {
            if (Celulas.Length == 0) throw new ArgumentException("Value cannot be an empty collection.", nameof(Celulas));
            this.Celulas = Celulas;
        }

        public GridRow(string RowsCelsCaptions) : this(RowsCelsCaptions.Ou(string.Empty).Split(","))
        {

        }
        public GridRow(params object[] Conteudo) : this(ParseConteudo(Conteudo))
        {
        }

        private static GridCel[] ParseConteudo(object[] Conteudo)
        {
            var Ret = new List<GridCel>();

            foreach (object o in Conteudo)
            {
                if (o is GridCel)
                {
                    Ret.Add((GridCel)o);
                } else if (o is WebControl)
                {
                    Ret.Add(new GridCel((WebControl)o));
                } else
                {

                    if (o is null)
                    {
                        Ret.Add(new GridCel(string.Empty));
                    } else
                    {
                        var CurAlinhamento = Alinhamento.ESQUERDA;

                        var StrAlign = o.ToString().ToLowerInvariant().PadRight(2, ' ');
                        var StrAlinhamento = StrAlign.Substring(StrAlign.Length - 2).Trim();

                        var Caption = o.ToString();

                        switch (StrAlinhamento)
                        {
                            case ":l":
                                CurAlinhamento = Alinhamento.ESQUERDA;
                                Caption = o.ToString().InverseRemove(0, 2);
                                break;
                            case ":c":
                                CurAlinhamento = Alinhamento.CENTRO;
                                Caption = o.ToString().InverseRemove(0, 2);
                                break;
                            case ":r":
                                CurAlinhamento = Alinhamento.DIREITA;
                                Caption = o.ToString().InverseRemove(0, 2);
                                break;
                        }

                        Ret.Add(new GridCel(Caption, CurAlinhamento));
                    }

                }
            }

            return Ret.ToArray();
        }

        internal bool EhHeaderRow { get; set; }

        protected override void ContruirComponente()
        {
            if (this.Celulas.SafeCount() == 0) return;

            foreach (var Cel in Celulas)
            {
                Cel.EhTH = EhHeaderRow;
                this.Controls.Add(Cel);

            }

        }

    }
}

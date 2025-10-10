using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public abstract class GridWebControlBase<T> : WebControl
    {
        protected GridWebControlBase(IEnumerable<T> Dados) : this(Dados, false, false, false)
        {

        }

        protected GridWebControlBase(IEnumerable<T> Dados, bool Responsible, bool Scrollable, bool Framed) :
            base((Responsible || Scrollable || Framed) ? "div" : "table", ObterCSSDoContainer(Responsible, Scrollable, Framed))
        {
            this.Dados = Dados;
            this.Responsible = Responsible;
            this.Scrollable = Scrollable;
            this.Framed = Framed;
        }

        public IEnumerable<T> Dados { get; }
        public bool Responsible { get; }
        public bool Scrollable { get; }
        public bool Framed { get; }


        public GridConfigs Configs { get; private set; }
        private static string ObterCSSDoContainer(bool Responsible, bool Scrollable, bool Framed)
        {

            if (!Responsible && !Scrollable && !Framed)
            {
                return "table";
            }

            var Ret = Responsible ? "table-responsible " : string.Empty;
            Ret += Scrollable ? "table-scrollable " : string.Empty;
            Ret += Framed ? "border rounded " : string.Empty;

            return Ret.Trim();



        }

        public void ExibirErro(string Mensagem = "Ocorreu um erro obtendo os dados para exibição", string IconClass = "fa fa-warning", string CssClass = null)
        {
            this.InfoErro = new ErroInfo(Mensagem, IconClass, CssClass);
        }

        private ErroInfo InfoErro { get; set; }

        protected override void ContruirComponente()
        {

            this.Configs = DefinirConfigs(new GridConfigs()) ?? new GridConfigs();

            var RowHeader = ObterHeaderRow(Dados);


            var Container = (WebControl)this;

            if (this.Responsible || this.Scrollable) Container = this.Append("table", "table");

            if (this.InfoErro is not null)
            {
                this.RenderErro(Container, RowHeader);
                DefinirEstilos(Container, Configs);
                return;
            }


            Container.Controls.Add(CriarHeader(RowHeader));
            Container.Controls.Add(CriarBody(Dados, RowHeader));

            DefinirEstilos(Container, Configs);

        }

        private WebControl CriarBody(IEnumerable<T> DadosParams, GridRow RowHeader)
        {
            var ParamsData = DadosParams.ToArray();
            if (ParamsData.SafeCount() == 0) return RenderVazio(RowHeader);

            var Body = new WebControl("tbody");
            Body.Controls.AddRange(ParamsData.Select(ObterDataRow));

            return Body;
        }

        private WebControl RenderVazio(GridRow RowHeader)
        {
            var Body = new WebControl("tbody");

            var Vazio = new WebControl("div", "grid-empty");
            Vazio.Append("i", Configs.IconeVazioCssClass);
            Vazio.Append("span").InserirTexto(Configs.MensagemVazia);

            var Cel = new GridCel(Vazio);

            if (RowHeader.Celulas.SafeCount() > 0)
            {
                Cel.Span = RowHeader.Celulas.Count();
            }

            var Row = new GridRow(new[] { Cel });

            Body.Controls.Add(Row);
            return Body;

        }

        private void DefinirEstilos(WebControl Container, GridConfigs GridConfigs)
        {
            var THead = Container.Controls.Find(x => x.TagName.Equals("thead"))!;
            //var TBody = Container.Controls.Find(x => x.TagName.Equals("tbody"))!;
            var THRow = THead?.Controls[0];

            if (GridConfigs.ZebradoLinhas) Container.AddClass("table-striped");
            if (GridConfigs.ZebradoColunas) Container.AddClass("table-striped-columns");
            if (GridConfigs.Hover) Container.AddClass("table-hover");

            switch (GridConfigs.Tamanho)
            {
                case TamanhosGrid.EXTRA_GRANDE:
                    Container.AddClass("table-xl");
                    break;
                case TamanhosGrid.GRANDE:
                    Container.AddClass("table-lg");
                    break;
                case TamanhosGrid.PEQUENO:
                    Container.AddClass("table-sm");
                    break;
                case TamanhosGrid.MINI:
                    Container.AddClass("table-xs");
                    break;
                case TamanhosGrid.PADRAO:
                default:
                    //Tamanho padrão nada adicionado
                    break;
            }


            if (GridConfigs.BordasEntreColunas & !GridConfigs.BordasDeLinhas) Container.AddClass("table-columned");
            if (GridConfigs.BordasEntreColunas & GridConfigs.BordasDeLinhas) Container.AddClass("table-bordered");
            if (!GridConfigs.BordasDeColunas & !GridConfigs.BordasDeLinhas) Container.AddClass("table-borderless");

            switch (GridConfigs.BordaHeader)
            {
                case BordasDeHeader.SOLIDA:
                    THRow?.AddClass("table-border-solid");
                    break;
                case BordasDeHeader.DUPLA:
                    THRow?.AddClass("border-double");
                    break;
                case BordasDeHeader.PADRAO:
                default:
                    //Borda padrão aplicada
                    break;
            }

        }

        private void RenderErro(WebControl Container, GridRow RowHeader)
        {
            var Body = new WebControl("tbody");

            var Erro = new WebControl("div", "grid-erro " + InfoErro.CssClass.Ou(string.Empty));
            Erro.Append("i", InfoErro.IconClass);
            Erro.Append("span").InserirTexto(InfoErro.Mensagem);

            var Cel = new GridCel(Erro);

            if (RowHeader.Celulas.SafeCount() > 0)
            {
                Cel.Span = RowHeader.Celulas.Count();
            }

            var Row = new GridRow(new[] { Cel });

            Body.Controls.Add(Row);

            Container.Controls.Add(CriarHeader(RowHeader));
            Container.Controls.Add(Body);

        }

        private WebControl CriarHeader(GridRow RowHeader)
        {
            var Header = new WebControl("thead");
            RowHeader.EhHeaderRow = true;
            Header.Controls.Add(RowHeader);

            return Header;

        }

        protected virtual GridConfigs DefinirConfigs(GridConfigs DefaultConfigs)
        {
            return DefaultConfigs;
        }

        protected abstract GridRow ObterHeaderRow(IEnumerable<T> Dados);

        protected abstract GridRow ObterDataRow(T DataItem);


        private record ErroInfo(string Mensagem, string IconClass, string CssClass)
        {
        };

        protected GridCel ToGridCel(string Conteudo)
        {
            return new GridCel(Conteudo);
        }
    }


}

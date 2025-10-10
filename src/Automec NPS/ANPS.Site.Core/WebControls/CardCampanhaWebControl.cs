using ANPS.Site.Core.Models.Campanha;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls;

public class CardCampanhaWebControl : WebControl
{
    private readonly CampanhaViewModel _Campanha;

    public CardCampanhaWebControl(CampanhaViewModel Campanha)
    {
        _Campanha = Campanha;
    }

    protected override void ContruirComponente()
    {

        this.AddClass("card js-card");
        this.AddAttribute(new TagAttribute("data-id", _Campanha.RegistroID.ToString()));
        MontarHeader();
        MontarBody();
        MontarFooter();
    }

    private void MontarFooter()
    {

        var Footer = this.Append("div", "card-footer");
        MontarFooterRow1(Footer);
        MontarFooterRow2(Footer);
        MontarFooterRowDpto(Footer);

    }

    private void MontarFooterRowDpto(WebControl Footer)
    {
        var Row = Footer.Append("div", "row border-top my-1 pt-1");
        var Col = Row.Append("div", "col-12", new TagAttribute("title", "Departamento"));
        Col.Append("i", "fa-light fa-chair-office me-2");
        Col.InserirTexto(_Campanha.Departamento.Nome);

    }

    private void MontarFooterRow2(WebControl Footer)
    {
        var Row = Footer.Append("div", "row");

        var Col1 = Row.Append("div", "col-6", new TagAttribute("title", "Iniciados"));
        Col1.Append("i", "fa-light fa-star-exclamation me-2");
        Col1.InserirTexto(_Campanha.Aberturas + " / " + CalcularPercentual(_Campanha.Aberturas, _Campanha.Disparos).ToString("n2") + "%");

        var Col2 = Row.Append("div", "col-6", new TagAttribute("title", "Pendentes"));
        Col2.Append("i", "fa-light fa-hourglass-start me-2");
        Col2.InserirTexto((_Campanha.Disparos - _Campanha.Aberturas) + " / " + CalcularPercentual(_Campanha.Disparos - _Campanha.Aberturas, _Campanha.Disparos).ToString("n2") + "%");

    }

    private Double CalcularPercentual(int Total, int Valor)
    {
        if (Total == 0) return 0;
        if (Valor == 0) return 0;

        return ((double)Total / Valor) * 100;

    }

    private void MontarFooterRow1(WebControl Footer)
    {
        var Row = Footer.Append("div", "row");

        var Col1 = Row.Append("div", "col-6", new TagAttribute("title", "Criação"));
        Col1.Append("i", "fa-light fa-calendar me-2");
        Col1.InserirTexto(_Campanha.Criacao.ToString("d"));

        var Col2 = Row.Append("div", "col-6", new TagAttribute("title", "Envios"));
        Col2.Append("i", "fa-light fa-paper-plane me-2");
        Col2.InserirTexto(_Campanha.Disparos.ToString());

    }

    private void MontarBody()
    {
        var Body = this.Append("div", "card-body");
        MontarGauge(Body);
        MontarDescricao(Body);

    }

    private void MontarDescricao(WebControl Body)
    {
        var Descricao = _Campanha.Descricao.Ou("-");
        Body.Append("div", "text-muted text-center").InserirTexto(Descricao);
    }

    private void MontarGauge(WebControl Body)
    {
        var Valor = _Campanha.NPS.Valor ?? 0;

        var Gauge = Body.Append("div", "gauge-container m-auto mb-3").Append("div", "gauge");

        Gauge.Append("div", "gauge-fill", new TagAttribute("style", $"background: {GerarCssGauge(MapearNpsParaEscala(_Campanha.NPS.Valor))}"));
        Gauge.Append("div", "gauge-inner").Append("div", "gauge-value", new TagAttribute("style", $"color:{ObterCorDoTextoGauge()}")).InserirTexto(ObterValorDoGauge());



    }

    private string ObterValorDoGauge()
    {
        return _Campanha.NPS.Valor?.ToString() ?? "-";
    }

    private string ObterCorDoTextoGauge()
    {
        return this._Campanha.NPS.Aval switch
        {
            Shared.DTOs.NPS.NPSAvais.RUIM => "#ff0000",
            Shared.DTOs.NPS.NPSAvais.NEUTRO => "orange",
            Shared.DTOs.NPS.NPSAvais.BOM => "#27ae60",
            _ => "#999"

        };


    }

    private void MontarHeader()
    {
        var Div = this.Append("div", "card-header py-2");
        Div.Append("h5", "mb-0").InserirTexto(this._Campanha.Nome);


    }

    private double MapearNpsParaEscala(int? NotaNps)
    {
        if (NotaNps is -100) return 1;

        double Nota = NotaNps ?? -100;
        return (Nota + 100) / 200 * 100;
    }

    private string GerarCssGauge(double Valor)
    {

        double GrauAtivo = (Valor / 100) * 360;
        var Cords = GrauAtivo.ToString("F2").Replace(",", ".");

        var Cor = this._Campanha.NPS.Aval switch
        {
            Shared.DTOs.NPS.NPSAvais.RUIM => "#ff0000",
            Shared.DTOs.NPS.NPSAvais.NEUTRO => "orange",
            Shared.DTOs.NPS.NPSAvais.BOM => "#27ae60",
            _ => "#e0e0e0"

        };

        return $"conic-gradient(from 0deg, {Cor} 0deg {Cords}deg, #e0e0e0 {Cords}deg 360deg)";

    }
}
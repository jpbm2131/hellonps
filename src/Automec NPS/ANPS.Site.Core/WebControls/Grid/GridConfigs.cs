namespace ANPS.Site.Core.WebControls;

public class GridConfigs
{
    public GridConfigs()
    {
        ZebradoLinhas = true;
        Hover = true;
        BordasDeLinhas = true;
        MensagemVazia = "Não há dados a serem exibidos.";
        IconeVazioCssClass = "fa-light fa-triangle-exclamation";
    }
    public bool ZebradoLinhas { get; set; }
    public bool ZebradoColunas { get; set; }
    public bool BordasEntreColunas { get; set; }
    public bool Hover { get; set; }
    public TamanhosGrid Tamanho { get; set; }
    public bool BordasDeLinhas { get; set; }
    public bool BordasDeColunas { get; set; }

    public BordasDeHeader BordaHeader { get; set; }
    public string MensagemVazia { get; set; }
    public string IconeVazioCssClass { get; set; }
}
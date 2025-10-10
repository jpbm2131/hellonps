namespace ANPS.Site.Core.WebControls;

public struct TagAttribute
{
    public TagAttribute(string Nome)
    {
        if (string.IsNullOrWhiteSpace(Nome))
        {
            throw new ArgumentException(nameof(Nome));
        }

        this.Nome = Nome ?? throw new ArgumentNullException(nameof(Nome));
        this.Valor = string.Empty;
    }
    public TagAttribute(string Nome, string Valor)
    {
        if (string.IsNullOrWhiteSpace(Nome))
        {
            throw new ArgumentException(nameof(Nome));
        }

        this.Nome = Nome ?? throw new ArgumentNullException(nameof(Nome));
        this.Valor = (!string.IsNullOrEmpty(Valor)) ? Valor : "";
    }


    public string Nome { get; set; }
    public string Valor { get; set; }
}
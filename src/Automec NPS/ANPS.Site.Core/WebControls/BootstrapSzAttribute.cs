namespace ANPS.Site.Core.WebControls;

public class BootstrapSzAttribute : Attribute
{
    public BootstrapSzAttribute(string Tamanho)
    {
        this.Tamanho = Tamanho;
    }

    public string Tamanho { get; set; }
}
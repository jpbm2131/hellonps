namespace ANPS.Site.Core.Bundlers;

public abstract class BundleSource
{
    internal BundleSource()
    {

    }

    public string Origem { get; }
    public bool NoBundle { get; set; }
    public bool EhCDN { get; protected set; }
    public int AgrupamentoIndex { get; set; }

    protected BundleSource(string Origem, TiposDeBundle BundleTipo = TiposDeBundle.INDEFINIDO)
    {
        this.Origem = Origem;

        if (BundleTipo == TiposDeBundle.INDEFINIDO)
        {
            this.TipoDeBundle = ConfirmarTipo(Origem);

            if (this.TipoDeBundle == TiposDeBundle.INDEFINIDO)
            {
                throw new NotSupportedException("Esse tipo de bundle/arquivo não é suportado");
            }
        } else
        {
            this.TipoDeBundle = BundleTipo;
        }

    }

    public static TiposDeBundle ConfirmarTipo(string Arquivo)
    {

        if (Arquivo.EndsWith(".js") || Arquivo.Contains(".js?")) return TiposDeBundle.SCRIPT;
        if (Arquivo.EndsWith(".css") || Arquivo.Contains(".css?")) return TiposDeBundle.CSS;

        return TiposDeBundle.INDEFINIDO;

    }

    public override string ToString()
    {
        return this.Origem ?? "N/A";
    }
    public TiposDeBundle TipoDeBundle { get; set; }
    public bool Virtual { get; set; }
}
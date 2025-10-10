namespace ANPS.Site.Core.Bundlers;

public class CDNBundleSource : BundleSource
{
    public CDNBundleSource(string Origem, TiposDeBundle BundleTipo) : base(Origem, BundleTipo)
    {
        this.EhCDN = true;
    }

    public static CDNBundleSource Create(TiposDeBundle BundleTipo, string Source)
    {

        if (BundleTipo == TiposDeBundle.SCRIPT)
        {
            return new JSCDNBundleSource(Source);
        }

        return new CDNBundleSource(Source, TiposDeBundle.CSS);

    }
}
public class JSCDNBundleSource : CDNBundleSource, IJSBundleSource
{
    public JSCDNBundleSource(string Origem) : base(Origem, TiposDeBundle.SCRIPT)
    {
    }

    #region Implementation of IJSBundleSource

    public JSLoadTipos TipoLoad { get; set; }
    public bool EhModulo { get; set; }

    #endregion
}
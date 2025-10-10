namespace ANPS.Site.Core.Bundlers;

public interface IJSBundleSource
{

    public JSLoadTipos TipoLoad { get; set; }
    public bool EhModulo { get; set; }
}
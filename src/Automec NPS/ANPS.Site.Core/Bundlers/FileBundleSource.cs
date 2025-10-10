namespace ANPS.Site.Core.Bundlers;

public class FileBundleSource : BundleSource
{
    public FileBundleSource(string Origem) : base(Origem)
    {

    }

    public bool Valido => Virtual || ValidarOrigem();

    private bool ValidarOrigem()
    {
        return File.Exists(Origem);
    }

    public static FileBundleSource Create(TiposDeBundle BundleTipo, string Source)
    {
        if (BundleTipo == TiposDeBundle.SCRIPT)
        {
            return new JSFileBundleSource(Source);
        }

        return new FileBundleSource(Source);

    }
}

public class JSFileBundleSource : FileBundleSource, IJSBundleSource
{


    public JSFileBundleSource(string Origem) : base(Origem)
    {
    }


    #region Implementation of IJSBundleSource

    public JSLoadTipos TipoLoad { get; set; }
    public bool EhModulo { get; set; }

    #endregion
}
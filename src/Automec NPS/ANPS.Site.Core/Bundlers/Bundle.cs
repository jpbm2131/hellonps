using System.Text.RegularExpressions;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.Bundlers;

public abstract class Bundle
{
    private string _CdnBase;

    internal Bundle()
    {

    }

    public string Versao { get; set; }
    public bool Versionar { get; set; }
    public string Nome { get; set; }
    public virtual BundleSource[] Sources { get; set; }
    public string EndPoint { get; set; }
    public TiposDeBundle Tipo { get; set; }
    public bool EhModulo { get; set; }

    public string CDNBase
    {
        get => _CdnBase;
        set
        {
            _CdnBase = value;
            if (_CdnBase.Ou(string.Empty).EndsWith("/"))
            {
                _CdnBase = _CdnBase.InverseRemove(0);
            }
        }
    }

    public JSLoadTipos JSLoadTipo { get; set; }
    public virtual string Render()
    {
        var FinalEndpoint = this.EndPoint;

        if (this.Versionar)
        {
            FinalEndpoint += "?v=" + this.Versao;
        }

        if (!FinalEndpoint.StartsWith("/") && !Regex.IsMatch(FinalEndpoint, "^https?:\\/\\/.+"))
        {
            FinalEndpoint = "/" + FinalEndpoint;
        }

        if (!this.CDNBase.IsNullOrEmpty())
        {
            FinalEndpoint = this.CDNBase + FinalEndpoint;
        }

       // FinalEndpoint = FinalEndpoint; //.ToLowerInvariant();

        switch (this.Tipo)
        {
            case TiposDeBundle.SCRIPT:
                var Modulo = EhModulo ? "type=\"module\"" : "";
                var TipoLoad = "";
                if (JSLoadTipo != JSLoadTipos.NENHUM)
                {
                    TipoLoad = JSLoadTipo == JSLoadTipos.ASYNC ? "async" : "defer";
                }

                return $"<script {TipoLoad} {Modulo} src=\"{FinalEndpoint}\" ></script>".SuperTrim();
            case TiposDeBundle.CSS:
                return $"<link rel=\"stylesheet\" type=\"text/css\" href=\"{FinalEndpoint}\" />".SuperTrim();
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

}
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.Bundlers;

internal class InvalidDirBundle : Bundle
{
    public bool EhDirEmpty { get; set; }

    public override string Render()
    {
        var STATE = EhDirEmpty ? "VAZIO" : "INEXISTENTE";

        switch (this.Tipo)
        {
            case TiposDeBundle.SCRIPT:
                var Modulo = EhModulo ? "module" : "";
                var TipoLoad = "";
                if (JSLoadTipo != JSLoadTipos.NENHUM)
                {
                    TipoLoad = JSLoadTipo == JSLoadTipos.ASYNC ? "async" : "defer";
                }

                return $"<!-- SCRIPT ENDPOINT {STATE} src=\"{this.EndPoint}\" {TipoLoad} {Modulo} -->".SuperTrim();
            case TiposDeBundle.CSS:
                return $"<!-- CSS ENDPOINT {STATE} href=\"{this.EndPoint}\" rel=\"stylesheet\" type=\"text/css\" />".SuperTrim();
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
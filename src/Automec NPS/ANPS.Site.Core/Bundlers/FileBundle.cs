using Pnukee.Framework.Net;

namespace ANPS.Site.Core.Bundlers
{
    internal class FileBundle : Bundle
    {

        public override string Render()
        {
            if (Valido) return base.Render();

            switch (this.Tipo)
            {
                case TiposDeBundle.SCRIPT:
                    var Modulo = EhModulo ? "module" : "";
                    var TipoLoad = "";
                    if (JSLoadTipo != JSLoadTipos.NENHUM)
                    {
                        TipoLoad = JSLoadTipo == JSLoadTipos.ASYNC ? "async" : "defer";
                    }

                    return $"<!-- SCRIPT ENDPOINT INVÁLIDO: src=\"{this.EndPoint}\" {TipoLoad} {Modulo} -->".SuperTrim();
                case TiposDeBundle.CSS:
                    return $"<!-- LINK CSS ENDPOINT INVÁLIDO: href=\"{this.EndPoint}\" rel=\"stylesheet\" type=\"text/css\" /-->".SuperTrim();
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        public bool Valido { get; set; }
    }
}

using ANPS.Lib.Rest;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ANPS.API.Code.Params.Campanhas
{
    public class AnaliseWPPParams
    {
        [FromForm, Requerido]
        public IFormFile ArquivoDados { get; set; }

        [FromForm, Requerido]
        public string TipoArquivo { get; set; }

        [FromForm, Requerido]
        public string TemplateID { get; set; }

    }
}

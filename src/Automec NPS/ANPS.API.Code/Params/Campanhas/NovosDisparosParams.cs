using System.ComponentModel.DataAnnotations;
using ANPS.Lib.Rest;

namespace ANPS.API.Code.Params.Campanhas
{
    public class NovosDisparosParams
    {
        [Requerido, MinLength(1, ErrorMessage = "Os dados deve ter pelo menos 1 elemento")]
        public string[] Disparos { get; set; }
        public DateTime? Agendamento { get; set; }
        [RequeridoNonZero]
        public int CampanhaID { get; set; }

        [Requerido]
        public string TemplateID { get; set; }


    }
}

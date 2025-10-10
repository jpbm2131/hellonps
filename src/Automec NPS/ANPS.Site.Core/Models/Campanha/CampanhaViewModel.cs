using ANPS.Lib.Bases;
using ANPS.Shared.DTOs.NPS;

namespace ANPS.Site.Core.Models.Campanha
{
    public class CampanhaViewModel : ObjetoNomeIndex
    {
        public string Descricao { get; set; }
        public DateTime Criacao { get; set; }
        public ObjetoNomeIndex Departamento { get; set; }
        public NPSValueModel NPS { get; set; }
        public int Disparos { get; set; }
        public int Aberturas { get; set; }

    }

    public class NPSValueModel
    {
        public int? Valor { get; set; }
        public NPSAvais Aval { get; set; }
    }
}

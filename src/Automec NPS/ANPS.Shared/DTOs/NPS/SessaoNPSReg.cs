using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.NPS
{
    public class SessaoNPSReg : ObjetoIndexado
    {
        public int EnvioID { get; set; }
        public int CampanhaID { get; set; }
        public int PesquisaID { get; set; }
        public int DisparoID { get; set; }
        public string JsonRespostas { get; set; }
        public bool Finalizada { get; set; }
        public double? IndiceNPS { get; set; }
    }
}

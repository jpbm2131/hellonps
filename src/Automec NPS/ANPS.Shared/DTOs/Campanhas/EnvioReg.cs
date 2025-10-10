using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Campanhas
{
    public class EnvioReg : ObjetoIndexado
    {
        public int DisparoID { get; set; }
        public string Destino { get; set; }
        public StatusDeEnvio Status { get; set; }
        public string Variaveis { get; set; }
        public DateTime? DisparadoEm { get; set; }
        public DateTime? UltimaAbertura { get; set; }
        public DateTime? ConcluidoEm { get; set; }
        public string SendProto { get; set; }
    }
}

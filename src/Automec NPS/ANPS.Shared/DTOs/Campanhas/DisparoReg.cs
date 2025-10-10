using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Campanhas
{
    public class DisparoReg : ObjetoIndexado
    {
        public int CampanhaID { get; set; }
        public int OperadorID { get; set; }
        public DateTime Criacao { get; set; }
        public CanaisDeDisparo Canal { get; set; }
        public int QuantDisparos { get; set; }
        public int QuantParciais { get; set; }
        public int QuantCompletadas { get; set; }
        public DateTime Agendamento { get; set; }
        public StatusDeDisparos Status { get; set; }
        public string MetaDataCanal { get; set; }
    }
}

using ANPS.Lib.Attributes;
using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Campanhas
{
    [SafeModel(true)]
    public class GatilhoSetupReg : ObjetoIndexado
    {
        public int CampanhaID { get; set; }
        public string EtapaID { get; set; }
        public string JSetup { get; set; }

    }
}

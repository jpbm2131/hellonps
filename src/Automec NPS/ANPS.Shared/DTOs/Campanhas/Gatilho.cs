using ANPS.Lib.Attributes;

namespace ANPS.Shared.DTOs.Campanhas
{
    [SafeModel(true)]
    public class Gatilho
    {
        public required IGatilhoMetaData MetaData { get; init; }
        public required GatilhoSetupReg[] Setups { get; init; }

    }

    public interface IGatilhoMetaData
    {
        string Tipo { get; }
        string EtapaID { get; }
    }
}

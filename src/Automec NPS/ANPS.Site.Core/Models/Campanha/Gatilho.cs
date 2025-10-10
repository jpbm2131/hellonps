using ANPS.Shared.DTOs.Campanhas;

namespace ANPS.Site.Core.Models.Campanha
{
    public class Gatilho
    {
        public IGatilhoMetaData MetaData { get; set; }
        public GatilhoSetup[] Setups { get; set; }
    }
}

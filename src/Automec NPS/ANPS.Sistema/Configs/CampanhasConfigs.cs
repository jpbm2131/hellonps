using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class CampanhasConfigs : ConfigsBase
{
    public CampanhasConfigs(IConfiguration Configurations) : base(Configurations, "Campanhas", true)
    {
    }


    public int QuantUltimasCampanhas { get; private set; }
}
using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class PesquisasConfigs : ConfigsBase
{
    public PesquisasConfigs(IConfiguration Configurations) : base(Configurations, "Pesquisas")
    {
    }


    public string PathPreview { get; private set; }
}
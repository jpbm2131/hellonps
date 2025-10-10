using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class OmniChannelConfigs : ConfigsBase
{
    public OmniChannelConfigs(IConfiguration Configurations) : base(Configurations, "Integracoes:Omnichannel")
    {
    }
    public int TokenTTLMinutos { get; private set; }
    public string LoginEndPoint { get; private set; }
    public string TemplatesEndpoint { get; set; }
}
using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Disparador.Configs;

internal class DisparosConfigs : ConfigsBase
{
    public DisparosConfigs(IConfiguration Configurations) : base(Configurations, "Disparos")
    {
    }

    public int HeartBeat { get; private set; } = 60000;
    public int NotificacaoDelayMins { get; private set; } = 30;
    public string OmniSendUrl { get; private set; }

}
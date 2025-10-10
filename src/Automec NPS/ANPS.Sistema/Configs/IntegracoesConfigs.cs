using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class IntegracoesConfigs
{
    private readonly IConfiguration _Configurations;
    private OmniChannelConfigs _OminiChannelConfigs;

    public IntegracoesConfigs(IConfiguration Configurations)
    {
        _Configurations = Configurations;
    }

    [JsonIgnore]
    [BindNever]
    public OmniChannelConfigs Omnichannel => _OminiChannelConfigs ??= new OmniChannelConfigs(_Configurations);
}
using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis.Extensions.Core.Configuration;

namespace ANPS.Sistema.Configs;

public class RedisConfigs : ConfigsBase
{
    public RedisConfigs(IConfiguration Configurations) : base(Configurations, "Conexoes:Redis")
    {
        this.Hosts = [new RedisHost()
        {
            Host = Configurations.GetValue<string>("Conexoes:Redis:Host"),
            Port = Configurations.GetValue<int>("Conexoes:Redis:Port")
        }];
    }
    public int ConnectTimeout { get; private set; } = 5000;
    public RedisHost[] Hosts { get; private set; }
    public int DataBase { get; private set; }
    public int PoolSize { get; private set; } = 5;
    public ConnectionSelectionStrategy EstrategiaDeConexao { get; private set; } = ConnectionSelectionStrategy.RoundRobin;
    public string Senha { get; private set; }
}
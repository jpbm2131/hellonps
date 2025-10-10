using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class PostgresConfigs : ConfigsBase
{
    public PostgresConfigs(IConfiguration Configurations) : base(Configurations, "Conexoes:Postgres")
    {

    }
    public string Server { get; private set; }
    public int Porta { get; private set; }
    public string Database { get; private set; }
    public string Usuario { get; private set; }
    public string Senha { get; private set; }
    public string LicKey { get; private set; }
}
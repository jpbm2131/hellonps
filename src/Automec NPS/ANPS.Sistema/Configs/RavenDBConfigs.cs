using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs;

public class RavenDBConfigs : ConfigsBase
{
    public RavenDBConfigs(IConfiguration Configurations) : base(Configurations, "Conexoes:RavenDB")
    {
    }

    public string EndPoint { get; private set; }
    public string DBNome { get; private set; }
    public string Certificado { get; private set; }
    public string CertificadoPwd { get; private set; }
}
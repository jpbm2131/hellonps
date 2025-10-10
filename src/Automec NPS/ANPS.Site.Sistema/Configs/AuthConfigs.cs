using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Site.Sistema.Configs
{
    public class AuthConfigs : ConfigsBase
    {
        public AuthConfigs(IConfiguration Configurations) : base(Configurations, "Auth")
        {
        }

        public string CryptoKey { get; private set; }
        public int TTLSessaoMinutos { get; private set; }
        public long IntervaloCacheFlushMin { get; set; }
        public long SlideTTLMin { get; private set; }
        public bool ReportarSessoesAtivas { get; private set; }
        public string TechToken { get; private set; }
        public string CookieNome { get; private set; }
    }

}

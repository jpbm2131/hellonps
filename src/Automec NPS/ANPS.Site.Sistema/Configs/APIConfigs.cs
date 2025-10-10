using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Site.Sistema.Configs
{
    public class APIConfigs : ConfigsBase
    {
        public APIConfigs(IConfiguration Configurations) : base(Configurations, "API")
        {
        }

        public Uri APIPublicaUrlBase { get; set; }

    }
}

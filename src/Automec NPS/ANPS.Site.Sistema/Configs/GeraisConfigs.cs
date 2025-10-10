using Microsoft.Extensions.Configuration;

namespace ANPS.Site.Sistema.Configs
{
    public class GeraisConfigs
    {
        public GeraisConfigs(IConfiguration Configurations)
        {
            Configurations.Bind(this, (Opts) =>
            {
                Opts.BindNonPublicProperties = true;
            });
        }

        public bool ClientEmDebuMode { get; private set; }
        public string NPSLinkPrefixo { get; private set; }
    }

}

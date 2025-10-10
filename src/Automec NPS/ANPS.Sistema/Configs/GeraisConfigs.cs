using Microsoft.Extensions.Configuration;

namespace ANPS.Sistema.Configs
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

        public string NPSLinkPrefixo { get; private set; }
        public string AppUrl { get; private set; }
    }
}

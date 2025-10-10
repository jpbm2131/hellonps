using ANPS.Lib.Bases;
using Microsoft.Extensions.Configuration;

namespace ANPS.Site.Sistema.Configs
{
    public class ConexoesConfigs : ConfigsBase
    {

        private RedisConfigs _RedisConfigs;

        public ConexoesConfigs(IConfiguration Configurations) : base(Configurations, "Conexoes", false)
        {
        }

        public RedisConfigs Redis => _RedisConfigs ??= new RedisConfigs(this.Configurations);
    }
}

using System.Text.Json.Serialization;
using ANPS.Lib.Bases;
using ANPS.Sistema.Configs;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;

namespace ANPS.Disparador.Configs
{
    public class ConexoesConfigs : ConfigsBase
    {
        private PostgresConfigs _PostgresConfigs;
        private RedisConfigs _RedisConfigs;
        private RavenDBConfigs _RavenDBConfigs;

        public ConexoesConfigs(IConfiguration Configurations) : base(Configurations, "Conexoes", false)
        {
        }

        [JsonIgnore]
        [BindNever]
        public PostgresConfigs Postgres => _PostgresConfigs ??= new PostgresConfigs(this.Configurations);
        [JsonIgnore]
        [BindNever]
        public RedisConfigs Redis => _RedisConfigs ??= new RedisConfigs(this.Configurations);

        [JsonIgnore]
        [BindNever]
        public RavenDBConfigs RavenDB => _RavenDBConfigs ??= new RavenDBConfigs(this.Configurations);
    }
}

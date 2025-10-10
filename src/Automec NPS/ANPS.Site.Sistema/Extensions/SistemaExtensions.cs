using ANPS.Lib.Adapters;
using ANPS.Site.Sistema.Rest;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Newtonsoft;

namespace ANPS.Site.Sistema.Extensions
{
    public static class SistemaExtensions
    {
        public static void AddConexoes(this IServiceCollection Services)
        {

            Services.AddSingleton((Bld) =>
            {

                var RedisConfigs = Bld.GetRequiredService<Configs.Configs>().Conexoes.Redis;

                var RedisExtConfigs = new RedisConfiguration()
                {
                    AbortOnConnectFail = false,
                    Hosts = RedisConfigs.Hosts,
                    ConnectTimeout = RedisConfigs.ConnectTimeout,
                    Database = RedisConfigs.DataBase,
                    PoolSize = RedisConfigs.PoolSize,
                    ConnectionSelectionStrategy = RedisConfigs.EstrategiaDeConexao,
                    Password = RedisConfigs.Senha,
                    ServerEnumerationStrategy = new()
                    {
                        Mode = ServerEnumerationStrategy.ModeOptions.All,
                        TargetRole = ServerEnumerationStrategy.TargetRoleOptions.Any,
                        UnreachableServerAction = ServerEnumerationStrategy.UnreachableServerActionOptions.Throw
                    }
                };

                var Factory = new RedisClientFactory([RedisExtConfigs], null, new NewtonsoftSerializer());
                Log.Information("Adicionado conector {Host} / DB {DB}", string.Join(',', RedisConfigs.Hosts.Select(x => $"{x.Host}:{x.Port}")), RedisConfigs.DataBase);

                return new RedisAdapter(Factory.GetDefaultRedisClient(), RedisConfigs.DataBase);

            });


            Services.AddSingleton<Conexoes.Conexoes>();

        }

        public static void AddRestBridge(this IServiceCollection Services)
        {
            Services.AddScoped<APIService>();
        }
        public static void AddSistema(this IServiceCollection Services)
        {

            Services.AddSingleton<Configs.Configs>();
            Services.AddConexoes();
            Services.AddRestBridge();
            Services.AddScoped<Sistema>();

        }


    }

}

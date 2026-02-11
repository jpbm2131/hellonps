using System.Collections;
using System.Security.Cryptography.X509Certificates;
using ANPS.Data;
using ANPS.Lib.Adapters;
using ANPS.Lib.JsonConverters;
using ANPS.Lib.Loggers;
using ANPS.Shared.Conectores;
using ANPS.Sistema.Configs;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Raven.Client.Documents;
using Raven.Client.Json.Serialization.NewtonsoftJson;
using Serilog;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Newtonsoft;

namespace ANPS.Sistema.Extensions
{
    public static class SistemaExtensions
    {
        public static void AddConexoes(this IServiceCollection Services)
        {
            Services.AddSingleton((Bld) =>
            {

                var Configs = Bld.GetRequiredService<Configs.Configs>();
                var PsgCfg = Configs.Conexoes.Postgres;

                var BDInfo = new PostgresBDInfo(PsgCfg.LicKey)
                {
                    AplicacaoNome = Configs.AppNome,
                    BDServer = PsgCfg.Server,
                    BDName = PsgCfg.Database,
                    BDUser = PsgCfg.Usuario,
                    BDSenha = PsgCfg.Senha,
                    TCPPorta = PsgCfg.Porta
                };

                var BDConector = new BDConector(BDInfo, new PostgreSQLBDEngine());
                BDConector.ExecutarSQL("Select now()");

                Log.Information("Adicionado BDInfo {Host} / DB {DB}", $"{BDInfo.BDServer}:{BDInfo.TCPPorta}", BDInfo.BDName);
                return BDInfo;

            });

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
                Log.Information("Adicionado conector {Host} / DB {DB}", string.Join(',', RedisConfigs.Hosts.Select(X => $"{X.Host}:{X.Port}")), RedisConfigs.DataBase);

                return new RedisAdapter(Factory.GetDefaultRedisClient(), RedisConfigs.DataBase);

            });

            Services.AddSingleton((Bld) =>
            {

                var RavenDBConfigs = Bld.GetRequiredService<Configs.Configs>().Conexoes.RavenDB;

                if (!File.Exists(RavenDBConfigs.Certificado))
                {
                    throw Log.Logger.ToErrorException(new InvalidOperationException("O Certificado do Raven não existe"));
                }

                try
                {

                    return new DocumentStore()
                    {


                        Urls = [RavenDBConfigs.EndPoint],

                        Conventions =
                        {
                            MaxNumberOfRequestsPerSession = 10,
                            FindCollectionName = (Type) => {

                                if (Type.IsAssignableTo(typeof(ICollection)) || Type.IsAssignableTo(typeof(ICollection)))
                                {
                                    return "COL-" + Type.Name.ToUpperInvariant().Replace("[]","");
                                }

                                return Type.Name.ToUpperInvariant();

                            },
                            FindIdentityProperty = (P) =>
                            {

                                if (P.ReflectedType.IsAssignableTo(typeof(IReadOnlyObjetoIndexado)))
                                    return P.Name == "RegistroID";

                                return P.Name == "Id";
                            },
                            Serialization = new NewtonsoftJsonSerializationConventions
                            {
                                CustomizeJsonSerializer = (Serializer) =>
                                {
                                    Serializer.TypeNameHandling = TypeNameHandling.None;
                                    Serializer.NullValueHandling = NullValueHandling.Ignore;
                                    Serializer.DateFormatHandling = DateFormatHandling.IsoDateFormat;
                                    Serializer.DefaultValueHandling = DefaultValueHandling.Include;
                                    Serializer.MissingMemberHandling = MissingMemberHandling.Ignore;
                                    Serializer.Converters.Add(new RavenCollectionWrapperJsonConverter());

                                }
                            }
                        },
                        Database = RavenDBConfigs.DBNome,
                        Certificate = X509CertificateLoader.LoadPkcs12FromFile(RavenDBConfigs.Certificado, RavenDBConfigs.CertificadoPwd, X509KeyStorageFlags.MachineKeySet)

                    }.Initialize();

                }
                catch (Exception Ex)
                {
                    Log.Error(Ex, "Erro iniciando o RavenDB DocumentStore");
                    throw;
                }



            });

            Services.AddSingleton<ConectoresFactory>();
        }

        public static void AddDataServices(this IServiceCollection Services)
        {
            Services.AddConexoes();
            Services.AddScoped((Bld) =>
            {

                var CnFactory = Bld.GetRequiredService<ConectoresFactory>();
                var Logger = Bld.GetRequiredService<Serilog.ILogger>();

                return new DataServices(Logger, CnFactory.ObterConectores());

            });
        }
        public static void AddSistema(this IServiceCollection Services)
        {
            Services.AddHttpClient("").ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (Sender, Cert, Chain, SslPolicyErrors) => true
            });

            Services.AddSingleton<Configs.Configs>();
            Services.AddDataServices();
            Services.AddScoped<Sistema>();

        }


    }

}

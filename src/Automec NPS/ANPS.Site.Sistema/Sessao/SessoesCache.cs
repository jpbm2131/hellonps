using Pnukee.Auth.Sessao;
using Serilog;

namespace ANPS.Site.Sistema.Sessao
{
    public class SessoesCache : SessoesDataCache
    {
        public SessoesCache(Conexoes.Conexoes Conexoes, Configs.Configs Configs, ILogger Logger) : base(ObterStorager(Conexoes, Logger), ObterCacheOptions(Configs), Logger)
        {
            this.Log.Information("Sessao Cache Iniciada");
        }

        private static RedisSessaoStorager ObterStorager(Conexoes.Conexoes Conexoes,  ILogger Logger)
        {
            return new RedisSessaoStorager(Conexoes.Redis.DB, Logger);
        }

        private static SessaoCacheOptions ObterCacheOptions(Configs.Configs Configs)
        {
            var AuthCfgs = Configs.Auth;

            return new SessaoCacheOptions()
            {
                IntervaloFlush = TimeSpan.FromMinutes(AuthCfgs.IntervaloCacheFlushMin),
                SlideTTL = TimeSpan.FromMinutes(AuthCfgs.SlideTTLMin),
                ReportarSessoesAtivas = AuthCfgs.ReportarSessoesAtivas,
            };
        }
    }

}

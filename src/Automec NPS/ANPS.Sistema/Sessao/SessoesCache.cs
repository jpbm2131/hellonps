using ANPS.Shared.Conectores;
using Pnukee.Auth.Sessao;
using Serilog;

namespace ANPS.Sistema.Sessao
{
    public class SessoesCache : SessoesDataCache
    {
        public SessoesCache(ConectoresFactory ConectoresFactory, Configs.Configs Configs, ILogger Logger) : base(ObterStorager(ConectoresFactory), ObterCacheOptions(Configs), Logger)
        {
            this.Log.Information("Sessao Cache Iniciada");
        }

        private static RedisSessaoStorage ObterStorager(ConectoresFactory ConectoresFactory)
        {
            return new RedisSessaoStorage(ConectoresFactory.ObterConectores().Redis);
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

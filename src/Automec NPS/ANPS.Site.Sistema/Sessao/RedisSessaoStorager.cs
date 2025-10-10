using ANPS.Lib;
using ANPS.Lib.Extensoes;
using Pnukee.Auth.Sessao;
using Serilog;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace ANPS.Site.Sistema.Sessao
{
    internal class RedisSessaoStorager : IWritableSessaoStorage
    {
        private readonly IRedisDatabase _Redis;


        public RedisSessaoStorager(IRedisDatabase Redis, ILogger Logger)
        {
            _Redis = Redis;
            this.Log = Logger.ForContext<RedisSessaoStorager>();
        }

        private ILogger Log { get; }

        #region Implementation of ISessaoStorager


        public async Task<ISessaoData> ObterSessaoData(string SessaoID, int UsuarioID, int? ClienteID)
        {
            var Key = string.Format(Constants.SESSAO_REDIS_TEMPLATE_KEY, (ClienteID is > 0 ? ClienteID.Value : "NULL"), UsuarioID, SessaoID);

            try
            {
                return await _Redis.GetAsync<SessaoDataInfo>(Key).IgnoreCtx();
            }
            catch (Exception Ex)
            {
                Log.Error(Ex, "Ocorreu um erro obtendo a sessão do redis");
                throw;
            }


        }


        #endregion

        #region Implementation of IWritableSessaoStorage

        public Task SalvarSessaoData(ISessaoData SessaoData)
        {
            var Key = ObterKey(SessaoData);
            return _Redis.AddAsync(Key, SessaoData, new DateTimeOffset(SessaoData.Validade));
        }

        public Task RemoverSessaoData(string SessaoID, int UsuarioID, int? ClienteID)
        {
            return _Redis.RemoveAsync(ObterKey(SessaoID, UsuarioID, ClienteID)).IgnoreCtx();
        }

        #endregion

        private string ObterKey(ISessaoData Sessao)
        {
            return ObterKey(Sessao.SessaoID, Sessao.UsuarioID, Sessao.ClienteID);
        }
        private string ObterKey(string SessaoID, int UsuarioID, int? ClienteID)
        {
            return string.Format(Constants.SESSAO_REDIS_TEMPLATE_KEY, (ClienteID is > 0 ? ClienteID.Value : "NULL"), UsuarioID, SessaoID);
        }

    }

}

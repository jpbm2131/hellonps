using ANPS.Lib;
using ANPS.Lib.Extensoes;
using Pnukee.Auth.Sessao;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace ANPS.Sistema.Sessao
{
    internal class RedisSessaoStorage : IWritableSessaoStorage
    {
        private readonly IRedisDatabase _Redis;



        public RedisSessaoStorage(IRedisDatabase Redis)
        {
            _Redis = Redis;
        }

        #region Implementation of ISessaoStorager

        public Task SalvarSessaoData(ISessaoData Sessao)
        {
            var Key = ObterKey(Sessao);
            return _Redis.AddAsync(Key, Sessao, new DateTimeOffset(Sessao.Validade));
        }

        private string ObterKey(ISessaoData Sessao)
        {
            return ObterKey(Sessao.SessaoID, Sessao.UsuarioID, Sessao.ClienteID);
        }
        private string ObterKey(string SessaoID, int UsuarioID, int? ClienteID)
        {
            return string.Format(Constants.SESSAO_REDIS_TEMPLATE_KEY, (ClienteID is > 0 ? ClienteID.Value : "NULL"), UsuarioID, SessaoID);
        }

        public async Task<ISessaoData> ObterSessaoData(string SessaoID, int UsuarioID, int? ClienteID)
        {
            return await _Redis.GetAsync<SessaoDataInfo>(ObterKey(SessaoID, UsuarioID, ClienteID)).IgnoreCtx();
        }
        public async Task RemoverSessaoData(string SessaoID, int UsuarioID, int? ClienteID)
        {
            await _Redis.RemoveAsync(ObterKey(SessaoID, UsuarioID, ClienteID)).IgnoreCtx();
        }

        #endregion
    }

}

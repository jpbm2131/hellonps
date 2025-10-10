using ANPS.Lib.Adapters;
using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;
using Raven.Client.Documents;

namespace ANPS.Shared.Conectores
{
    public class ConectoresFactory
    {
        private readonly PostgresBDInfo _BDInfo;
        private readonly RedisAdapter _Redis;
        private readonly IDocumentStore _RavenDBDocStore;

        public ConectoresFactory(PostgresBDInfo BDInfo, RedisAdapter Redis, IDocumentStore RavenDBDocStore)
        {
            _BDInfo = BDInfo;
            _Redis = Redis;
            _RavenDBDocStore = RavenDBDocStore;
        }

        public Conectores ObterConectores()
        {
            return new Conectores(CriarBDConector, _Redis, _RavenDBDocStore);
        }

        private BDConector CriarBDConector()
        {
            return new BDConector(_BDInfo, new PostgreSQLBDEngine(_BDInfo.LicKey));
        }
    }
}

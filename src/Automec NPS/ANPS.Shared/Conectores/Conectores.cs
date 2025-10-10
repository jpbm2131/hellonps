using ANPS.Lib.Adapters;
using Pnukee.Framework.Net.Data.BD;
using Raven.Client.Documents;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace ANPS.Shared.Conectores;

public class Conectores
{


    private readonly Lazy<BDConector> _LazyBDConector;

    internal Conectores(Func<BDConector> BDConectorFactory, RedisAdapter Redis, IDocumentStore RavenDBDocStore)
    {
        this.RavenDB = RavenDBDocStore;
        this.Redis = Redis.DB;
        _LazyBDConector = new Lazy<BDConector>(BDConectorFactory);
    }

    public BDConector BDConector => _LazyBDConector.Value;
    public IRedisDatabase Redis { get; }
    public IDocumentStore RavenDB { get; }
}
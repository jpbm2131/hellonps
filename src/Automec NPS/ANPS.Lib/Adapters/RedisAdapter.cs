using StackExchange.Redis.Extensions.Core.Abstractions;

namespace ANPS.Lib.Adapters
{
    public class RedisAdapter
    {
        public RedisAdapter(IRedisClient Redis, int DataBaseNumero)
        {
            this.Redis = Redis;
            this.DataBaseNumero = DataBaseNumero;
        }

        private IRedisClient Redis { get; }
        private int DataBaseNumero { get; }
        public IRedisDatabase DB => Redis.GetDb(DataBaseNumero);

    }

}

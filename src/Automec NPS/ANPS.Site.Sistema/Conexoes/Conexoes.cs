using ANPS.Lib.Adapters;

namespace ANPS.Site.Sistema.Conexoes
{
    public class Conexoes
    {
        public Conexoes(RedisAdapter Redis)
        {
            this.Redis = Redis;
        }

        public RedisAdapter Redis { get; }
    }

}

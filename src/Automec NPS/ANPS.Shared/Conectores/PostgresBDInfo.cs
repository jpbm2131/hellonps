using Pnukee.Framework.Net.Data.BD;
using Pnukee.Framework.Net.Data.BD.PostgreSQL;

namespace ANPS.Shared.Conectores
{
    public class PostgresBDInfo : BDInfo
    {
        public PostgresBDInfo(string LicKey) : base(new PostgreSQLCnStringProvider())
        {
            this.LicKey = LicKey;
        }


        public string LicKey { get; }

    }

}

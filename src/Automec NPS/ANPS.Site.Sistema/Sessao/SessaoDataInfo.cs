using Newtonsoft.Json;
using Pnukee.Auth.Sessao;

namespace ANPS.Site.Sistema.Sessao
{
    public class SessaoDataInfo : ISessaoData
    {
        #region Implementation of ISessaoItem

        [JsonConstructor]
        public SessaoDataInfo(int UsuarioID, int ClienteID, string SessaoID, DateTime Validade, string OperadorNome, string ClienteNome)
        {
            this.UsuarioID = UsuarioID;
            this.ClienteID = ClienteID;
            this.SessaoID = SessaoID;
            this.Validade = Validade;
            this.UltimoPing = Validade;
            this.OperadorNome = OperadorNome;
            this.ClienteNome = ClienteNome;

        }

        public int UsuarioID { get; }
        public int? ClienteID { get; }
        public string SessaoID { get; }
        public DateTime Validade { get; set; }
        public DateTime UltimoPing { get; set; }

        public string OperadorNome { get; }
        public string ClienteNome { get; }
        #endregion
    }

}

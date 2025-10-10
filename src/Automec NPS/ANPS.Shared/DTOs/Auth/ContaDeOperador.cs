using ANPS.Shared.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.Shared.DTOs.Auth
{
    public class ContaDeOperadorReg : IObjetoIndexado
    {
        #region Implementation of IObjetoIndexado

        public string Nome { get; set; }
        public int RegistroID { get; set; }

        public string Username { get; set; }
        public string Senha { get; set; }
        public bool Bloqueado { get; set; }
        public DateTime? UltimoAcesso { get; set; }
        public AutenticacaoFlags AuthFlags { get; set; }

        #endregion
    }
}

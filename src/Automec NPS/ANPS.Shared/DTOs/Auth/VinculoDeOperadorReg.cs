using ANPS.Lib.Bases;
using ANPS.Shared.Sessao;

namespace ANPS.Shared.DTOs.Auth
{
    public class VinculoDeOperadorReg : ObjetoIndexado
    {
        public ClassesDeAcesso ClassesDeAcesso { get; set; }
        public int ClienteID { get; set; }
        public int OperadorID { get; set; }
        public byte[] Permissoes { get; set; }
        public byte[] Proibicoes { get; set; }
        public bool Bloqueado { get; set; }
    }
}

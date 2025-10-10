using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.Shared.DTOs.Identidades
{
    public record UsuarioData(
        int RegistroID,
        string Nome,
        string Username,
        ClassesDeAcesso ClasseDeAcesso,
        bool Bloqueado,
        byte[] PermissoesIDs,
        byte[] ProibicoesIDs,
        int ClienteID)
        : IReadOnlyObjetoNomeIndex
    {
        public OperadorReg ToOperadorReg(int OperadorID = 0)
        {
            return new OperadorReg()
            {
                RegistroID = OperadorID,
                Nome = this.Nome
            };
        }

        public ContaDeOperadorReg ToContaReg(int OperadorID)
        {

            return new ContaDeOperadorReg()
            {
                RegistroID = OperadorID,
                AuthFlags = AutenticacaoFlags.REQUER_TROCAR_SENHA,
                Bloqueado = this.Bloqueado,
                Nome = this.Nome,
                Senha = this.Username.ToLowerInvariant(),
                Username = this.Username.ToLowerInvariant()
            };

        }

        public VinculoDeOperadorReg ToVinculoReg(int OperadorID, int AssociacaoID = 0)
        {
            return new VinculoDeOperadorReg()
            {
                RegistroID = AssociacaoID,
                ClassesDeAcesso = this.ClasseDeAcesso,
                ClienteID = this.ClienteID,
                OperadorID = OperadorID,
                Permissoes = this.PermissoesIDs,
                Proibicoes = this.ProibicoesIDs,
                Bloqueado = this.Bloqueado
            };
        }
    }
}

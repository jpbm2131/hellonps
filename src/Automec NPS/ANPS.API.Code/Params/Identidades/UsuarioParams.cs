using ANPS.Lib.Rest;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.Sessao;

namespace ANPS.API.Code.Params.Identidades
{
    public class UsuarioParams
    {
        [Requerido]
        public string Nome { get; set; }

        [Requerido]
        public string Username { get; set; }

        [Requerido]
        public ClassesDeAcesso ClasseDeAcesso { get; set; }

        public bool Bloqueado { get; set; }
        public byte[] PermissoesIDs { get; set; }
        public byte[] ProibicoesIDs { get; set; }


        public UsuarioData ToDTO(int ClienteID, int OperadorID = 0)
        {

            return new UsuarioData(
                OperadorID,
                this.Nome,
                this.Username,
                 this.ClasseDeAcesso,
                 this.Bloqueado,
                 this.PermissoesIDs ?? [],
                 this.ProibicoesIDs ?? [],
                 ClienteID
            );

        }
    }
}

using ANPS.Lib.Models;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.API.Code.Models.Auth
{
    public class Sessao
    {
        public Sessao(Sistema.Sessao.Sessao DTO)
        {
            this.Operador = DTO.Operador;
            this.Cliente = DTO.Cliente;
            this.Permissoes = DTO.PermissoesIDs;
            this.Proibicoes = DTO.ProibicoesIDs;
            this.ClasseDeAcesso = new EnumInfo<ClassesDeAcesso>(DTO.ClasseDeAcesso);
            this.Token = DTO.Token;
            this.Expiracao = DTO.Validade;
        }

        public string Token { get; set; }

        public IObjetoNomeIndex Operador { get; }
        public IObjetoNomeIndex Cliente { get; }

        public byte[] Permissoes { get; }
        public byte[] Proibicoes { get; }
        public EnumInfo<ClassesDeAcesso> ClasseDeAcesso { get; }

        public DateTime Expiracao { get; }
    }

}

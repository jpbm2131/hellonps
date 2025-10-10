using ANPS.Lib.Bases;
using ANPS.Shared.Sessao;
using Pnukee.Auth.Sessao;
using Pnukee.Auth.Tokenizacao;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Sessao
{
    public class Sessao : SessaoBase<ClassesDeAcesso, AutenticacaoFlags>
    {
        public IObjetoNomeIndex Operador { get; private set; }
        public IObjetoNomeIndex Cliente { get; private set; }

        public static RetornoDeOperacao<Sessao> CriarDoToken(IToken Token, SessaoDataInfo SessaoDataInfo)
        {
            if (SessaoDataInfo == null) throw new ArgumentNullException(nameof(SessaoDataInfo));

            var RetSessao = FromToken(Token, (_) => new Sessao());
            if (!RetSessao) return RetSessao;

            var S = RetSessao.Retorno;

            S.Operador = new ObjetoNomeIndex(S.UsuarioID, SessaoDataInfo.OperadorNome);

            if (S.ClienteID > 0)
            {
                S.Cliente = new ObjetoNomeIndex(S.ClienteID, SessaoDataInfo.ClienteNome);
            }

            return RetSessao;

        }

        public static RetornoDeOperacao<Sessao> CriarDoToken(string CryptoKey, string Token, SessaoDataInfo SessaoDataInfo)
        {
            if (SessaoDataInfo == null) throw new ArgumentNullException(nameof(SessaoDataInfo));

            var RetSessao = FromToken(CryptoKey, Token, (_) => new Sessao());
            if (!RetSessao) return RetSessao;

            var S = RetSessao.Retorno;

            S.Operador = new ObjetoNomeIndex(S.UsuarioID, SessaoDataInfo.OperadorNome);

            if (S.ClienteID > 0)
            {
                S.Cliente = new ObjetoNomeIndex(S.ClienteID, SessaoDataInfo.ClienteNome);
            }

            return RetSessao;

        }

        internal ISessaoData ObterSessaoItem()
        {
            return new SessaoDataInfo(
                this.UsuarioID,
                this.ClienteID,
                this.SessaoID,
                this.Validade,
                this.Operador.Nome,
                this.Cliente?.Nome);

        }


    }


}

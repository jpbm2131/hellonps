using ANPS.Shared.Sessao;
using Pnukee.Auth.Permissoes;
using Pnukee.Auth.Sessao;
using Pnukee.Auth.Tokenizacao;
using Pnukee.Framework.Net;

namespace ANPS.Site.Sistema.Sessao
{
    public class Sessao : SessaoBase<ClassesDeAcesso, AutenticacaoFlags>
    {

        public Operador Operador { get; private set; }
        public Cliente Cliente { get; private set; }

        private IPermissao[] PermissoesDoSistema { get; set; }

        public static RetornoDeOperacao<Sessao> CriarDoToken(IToken Token, SessaoDataInfo SessaoDataInfo, IPermissao[] PermissoesDoSistema)
        {
            if (SessaoDataInfo == null) throw new ArgumentNullException(nameof(SessaoDataInfo));
            if (PermissoesDoSistema == null) throw new ArgumentNullException(nameof(PermissoesDoSistema));


            var RetSessao = FromToken(Token, (_) => new Sessao());
            if (!RetSessao) return RetSessao;

            var S = RetSessao.Retorno;

            S.PermissoesDoSistema = PermissoesDoSistema;

            S.Operador = new Operador()
            {
                Nome = SessaoDataInfo.OperadorNome,
                OperadorID = S.UsuarioID,
                ClasseAcesso = S.ClasseDeAcesso
            };

            if (S.ClienteID > 0)
            {
                S.Cliente = new Cliente()
                {
                    ClienteID = S.ClienteID,
                    Nome = SessaoDataInfo.ClienteNome
                };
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

        public bool EhPermitido(string PermissaoKey)
        {
            if (this.ClienteID == 0) return false;
            if (EhProibido(PermissaoKey)) return false;

            var Perm = PermissoesDoSistema.FirstOrDefault(X => X.Key.Equals(PermissaoKey, StringComparison.OrdinalIgnoreCase));
            if (Perm is null) return true;
            if (Perm.ObterClasseDeAcesso() <= (int)this.ClasseDeAcesso) return true;

            return this.PermissoesIDs.Any(X => X.Equals(Perm.PermissaoID));

        }

        private bool EhProibido(string PermissaoKey)
        {
            if (this.ClienteID == 0) return true;

            var Perm = PermissoesDoSistema.FirstOrDefault(X => X.Key.Equals(PermissaoKey, StringComparison.OrdinalIgnoreCase));
            if (Perm is null) return false;

            return this.ProibicoesIDs.Any(X => X.Equals(Perm.PermissaoID));
        }
    }
}

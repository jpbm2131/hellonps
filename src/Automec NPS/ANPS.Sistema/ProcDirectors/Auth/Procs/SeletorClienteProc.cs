using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Auth;
using ANPS.Sistema.Sessao;
using Pnukee.Auth;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Auth
{
    internal class SeletorClienteProc : DirectorProcessadorBase<SeletorClienteProc.SkeletonObj, Sessao.Sessao>
    {
        private readonly SessoesCache _SessoesCache;
        private readonly Sessao.Sessao _CurSessao;
        private readonly int _ClienteID;

        internal class SkeletonObj : SkeletonBase
        {
            public bool RetornarSessaoAtual { get; set; }
            public AssociacaoOperadorClienteReg[] Associacoes { get; set; }
            public AssociacaoOperadorClienteReg AssociacaoDefinida { get; set; }
            public string Token { get; set; }
            public Sessao.Sessao Sessao { get; set; }
        }

        public SeletorClienteProc(Sistema Sistema, SessoesCache SessoesCache, Sessao.Sessao CurSessao, int ClienteID) : base(Sistema, new SkeletonObj())
        {
            _SessoesCache = SessoesCache ?? throw new ArgumentNullException(nameof(SessoesCache));
            _CurSessao = CurSessao;
            _ClienteID = ClienteID;

            Skeleton.RetornarSessaoAtual = _CurSessao.ClienteID.Equals(ClienteID);

        }



        #region Overrides of DirectorProcessadorBase<SkeletonObj,Sessao>

        protected override RetornoDeOperacao<Sessao.Sessao> ObterResultadoInterno()
        {
            if (Skeleton.RetornarSessaoAtual) return new RetornoDeOperacao<Sessao.Sessao>(_CurSessao);

            CheckExec(nameof(ProcessarAssociacao));
            SetExec(nameof(GerarToken));

            this.RegistrarUltimoAcesso().CallAsync(Log);

            return new RetornoDeOperacao<Sessao.Sessao>(Skeleton.Sessao);
        }

        #endregion

        private async Task RegistrarUltimoAcesso()
        {
            await Sistema.DataServices.Auth.RegistrarUltimoAcesso(Skeleton.Sessao.UsuarioID, Skeleton.AssociacaoDefinida.RegistroID).IgnoreCtx();
        }


        public async Task CarregarAssociacoes()
        {
            if (!Skeleton.EhValido) return;
            if (Skeleton.RetornarSessaoAtual) return;

            SetExec(nameof(CarregarAssociacoes));

            var Associacoes = await DServices.Auth.ObterAssociacoesDoOperador(_CurSessao.UsuarioID).IgnoreCtx();
            if (!Associacoes.Any())
            {
                Log.Warning("O operador não está associado com nenhum cliente");
                Skeleton.Erro = new APPException("Operador não associado a nenhum cliente", HttpStatus: 401);
            }


            if (Associacoes.Length == 1)
            {
                if (!_ClienteID.Equals(Associacoes.First().ClienteID))
                {
                    SetErro(new BadRequestException("O operador não não está associado a este cliente"));
                    return;
                }


                Skeleton.RetornarSessaoAtual = true;
                return;
            }

            Skeleton.Associacoes = Associacoes;

        }

        public void ProcessarAssociacao()
        {
            if (!Skeleton.EhValido) return;
            if (Skeleton.RetornarSessaoAtual) return;

            CheckExec(nameof(CarregarAssociacoes));
            SetExec(nameof(ProcessarAssociacao));

            var Associacoes = Skeleton.Associacoes;

            var Associacao = Associacoes.FirstOrDefault(X => X.ClienteID.Equals(_ClienteID));

            if (Associacao is null)
            {
                SetErro(new BadRequestException("O operador não não está associado a este cliente"));
                return;
            }


            if (Associacao.AssociacaoBloqueada)
            {
                Log.Warning("A associação #{RegistroID} do operador/cliente #{OperadorID}/#{ClienteID} está bloqueada", Associacao.RegistroID, Associacao.OperadorID, Associacao.ClienteID);
                Skeleton.Erro = new APPException("O acesso a este cliente foi bloqueado. Entre em contato com o administrador", HttpStatus: 401);
            }

            if (Associacao.ClienteBloqueado)
            {
                Log.Warning("Acesso à associação operador/cliente #{OperadorID}/#{ClienteID} restringido. Cliente Bloqueado", Associacao.OperadorID, Associacao.ClienteID);
                Skeleton.Erro = new APPException("Esta conta de cliente está bloqueada no momento.", HttpStatus: 401);
            }

            Skeleton.AssociacaoDefinida = Associacao;

        }

        public void GerarToken()
        {
            if (!Skeleton.EhValido) return;
            if (Skeleton.RetornarSessaoAtual) return;

            CheckExec(nameof(ProcessarAssociacao));
            SetExec(nameof(GerarToken));

            var A = Skeleton.AssociacaoDefinida;

            var TokenRet = AuthService.CriarToken(
                Sistema.Configs.Auth.CryptoKey,
                _CurSessao.UsuarioID,
                A.ClienteID,
                0,
                _CurSessao.Validade,
                (byte)_CurSessao.Flags,
                (byte)A.ClassesDeAcesso,
                A.Permissoes,
                A.Proibicoes
            );

            if (!TokenRet)
            {
                SetErro(TokenRet.Exception, "Ocorreu um erro gerando o Token");
                return;
            }


            Skeleton.Token = TokenRet.Retorno;


        }

        public async Task ConstruirSessao()
        {
            if (!Skeleton.EhValido) return;
            if (Skeleton.RetornarSessaoAtual) return;

            CheckExec(nameof(GerarToken));
            SetExec(nameof(ConstruirSessao));

            var TKDataRet = AuthService.ParseToken(Sistema.Configs.Auth.CryptoKey, Skeleton.Token);
            var TK = TKDataRet.Retorno;

            var SessaoInfo = new SessaoDataInfo(
                TK.UsuarioID,
                TK.ClienteID,
                TK.SessaoID,
                TK.Expiracao.DateTime,
                _CurSessao.Operador.Nome,
                Skeleton.AssociacaoDefinida.ClienteNome
            );

            var SessaoRet = Sessao.Sessao.CriarDoToken(Sistema.Configs.Auth.CryptoKey, Skeleton.Token, SessaoInfo);
            if (!SessaoRet)
            {
                SetErro(new APPException("Ocorreu um erro criando a sessão do operador", SessaoRet.Exception));
                return;
            }

            await _SessoesCache.RegistrarSessaoData(SessaoRet.Retorno.ObterSessaoItem());
            Skeleton.Sessao = SessaoRet.Retorno;
        }

        public Task RevogarSessaoAnterior()
        {
            return _SessoesCache.RevogarSessaoData(_CurSessao.SessaoID, _CurSessao.UsuarioID, _CurSessao.ClienteID > 0 ? _CurSessao.ClienteID : null);
        }
    }

}

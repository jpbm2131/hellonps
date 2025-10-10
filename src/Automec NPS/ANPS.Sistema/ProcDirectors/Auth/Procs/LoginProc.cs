using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.Sessao;
using ANPS.Sistema.Sessao;
using Pnukee.Auth;
using Pnukee.Auth.PasswordHelper;
using Pnukee.Framework.Net;
using SessoesCache = ANPS.Sistema.Sessao.SessoesCache;

namespace ANPS.Sistema.ProcDirectors.Auth
{
    internal class LoginProc : DirectorProcessadorBase<LoginProc.SkeletonObj, Sessao.Sessao>
    {
        private readonly SessoesCache _SessoesCache;
        private readonly string _Usuario;
        private readonly string _Senha;

        internal class SkeletonObj : SkeletonBase
        {
            public ContaDeOperadorReg OperadorReg { get; set; }
            public bool RequerAtualizacaoDeSenha { get; set; }
            public AssociacaoOperadorClienteReg AssociacaoDefinida { get; set; }
            public string Token { get; set; }
            public Sessao.Sessao Sessao { get; set; }

        }

        public LoginProc(Sistema Sistema, SessoesCache SessoesCache, string Usuario, string Senha) : base(Sistema, new SkeletonObj())
        {
            _SessoesCache = SessoesCache ?? throw new ArgumentNullException(nameof(SessoesCache));
            _Usuario = Usuario;
            _Senha = Senha;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,IResultSet>


        protected override RetornoDeOperacao<Sessao.Sessao> ObterResultadoInterno()
        {
            if (Skeleton.RequerAtualizacaoDeSenha) this.AtualizarSenha().CallAsync(Log);
            this.RegistrarUltimoAcesso().CallAsync(Log);

            return new RetornoDeOperacao<Sessao.Sessao>(Skeleton.Sessao);

        }

        private async Task RegistrarUltimoAcesso()
        {
            await Sistema.DataServices.Auth.RegistrarUltimoAcesso(Skeleton.OperadorReg.RegistroID, Skeleton.AssociacaoDefinida?.RegistroID).IgnoreCtx();
        }

        private Task AtualizarSenha()
        {
            var NovaSenhaHash = AuthService.GerarNovoHashDeSenha(_Usuario, _Senha);
            return DServices.Auth.AtualizarPassword(Skeleton.OperadorReg.RegistroID, NovaSenhaHash).IgnoreCtx();

        }



        #endregion

        public void ValidarCredenciais()
        {
            if (!Skeleton.EhValido) return;

            if (_Usuario.IsNullOrEmpty()) SetErro(new BadRequestException("Usuário não especificado"));
            if (_Senha.IsNullOrEmpty()) SetErro(new BadRequestException("Senha não especificada"));

        }

        public async Task ObterOperadorPeloUsername()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterOperadorPeloUsername));

            var Operador = await DServices.Auth.ObterContaDoOperadorPeloUsername(_Usuario).IgnoreCtx();
            if (Operador is null)
            {
                SetErro(new APPException("Credenciais inválidas", HttpStatus: 401));
                return;
            }

            Skeleton.OperadorReg = Operador;
        }

        public void AutenticarCredenciais()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterOperadorPeloUsername));

            var AuthRet = AuthService.ValidarCredenciais(_Usuario, _Senha, Skeleton.OperadorReg.Senha);

            switch (AuthRet)
            {
                case ValidacaoResults.INVALIDO:
                    Log.Warning("Senha inválida na autenticação de {username}", _Usuario);
                    Skeleton.Erro = new APPException("Credenciais inválidas", HttpStatus: 401);
                    return;
                case ValidacaoResults.VALIDO:
                    return;
                case ValidacaoResults.VALIDO_DESATUALIZADO:
                    Skeleton.RequerAtualizacaoDeSenha = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        public async Task ProcessarAssociacao()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterOperadorPeloUsername));

            var Associacoes = await DServices.Auth.ObterAssociacoesDoOperador(Skeleton.OperadorReg.RegistroID).IgnoreCtx();
            if (!Associacoes.Any())
            {
                Log.Warning("O operador {OperadorID}-{username} não está associado com nenhum cliente", Skeleton.OperadorReg.RegistroID, _Usuario);
                Skeleton.Erro = new APPException("Operador não associado a nenhum cliente", HttpStatus: 401);
            }

            if (Associacoes.Length == 1)
            {
                var Associacao = Associacoes[0];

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

            } else
            {
                Log.Warning("O operador possui mais de uma associação");
            }


        }

        public void GerarToken()
        {
            var A = Skeleton.AssociacaoDefinida;
            var TemAssociacao = A is not null;

            var ClienteID = TemAssociacao ? A.ClienteID : 0;
            var ClasseAcesso = TemAssociacao ? A.ClassesDeAcesso : ClassesDeAcesso.USUARIO;
            var Permissoes = TemAssociacao ? A.Permissoes : [];
            var Proibicoes = TemAssociacao ? A.Proibicoes : [];

            var TokenRet = AuthService.CriarToken(
                Sistema.Configs.Auth.CryptoKey,
                Skeleton.OperadorReg.RegistroID,
                ClienteID,
                0,
                DateTime.Now.AddMinutes(Sistema.Configs.Auth.TTLSessaoMinutos),
                (byte)Skeleton.OperadorReg.AuthFlags,
                (byte)ClasseAcesso,
                Permissoes,
                Proibicoes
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
            var TKDataRet = AuthService.ParseToken(Sistema.Configs.Auth.CryptoKey, Skeleton.Token);
            var TK = TKDataRet.Retorno;

            var SessaoInfo = new SessaoDataInfo(
                TK.UsuarioID,
                TK.ClienteID,
                TK.SessaoID,
                TK.Expiracao.DateTime,
                Skeleton.OperadorReg.Nome,
                Skeleton?.AssociacaoDefinida?.ClienteNome
            );

            var SessaoRet = Sessao.Sessao.CriarDoToken(TKDataRet.Retorno, SessaoInfo);
            if (!SessaoRet)
            {
                SetErro(new APPException("Ocorreu um erro criando a sessão do operador", SessaoRet.Exception));
                return;
            }

            await _SessoesCache.RegistrarSessaoData(SessaoRet.Retorno.ObterSessaoItem());
            Skeleton.Sessao = SessaoRet.Retorno;
        }

        public void ChecarRestricoes()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterOperadorPeloUsername));

            if (Skeleton.OperadorReg.Bloqueado)
            {
                Log.Warning("O operador do login {Username} está bloqueado", _Usuario);
                Skeleton.Erro = new APPException("Operador bloqueado", HttpStatus: 403);
            }

            //Se houverem AuthFlags colocar aqui.
        }
    }

}

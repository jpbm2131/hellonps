using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.Sessao;
using Pnukee.Auth.Tokenizacao;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Auth.Procs
{
    internal class AlterarSenhaProc : DirectorProcessadorBase<AlterarSenhaProc.SkeletonObj, ResultSet>
    {
        private readonly int _OperadorID;
        private readonly string _Senha;
        private readonly string _ConfirmaSenha;
        private readonly string _CurrentToken;

        internal class SkeletonObj : SkeletonBase
        {
            public ContaDeOperadorReg ContaOperador { get; set; }
            public IToken Token { get; set; }
        }

        public AlterarSenhaProc(Sistema Sistema, int OperadorID, string Senha, string ConfirmaSenha, string CurrentToken) : base(Sistema, new SkeletonObj())
        {
            if (string.IsNullOrWhiteSpace(Senha)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Senha));
            if (string.IsNullOrWhiteSpace(ConfirmaSenha)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(ConfirmaSenha));
            if (string.IsNullOrWhiteSpace(CurrentToken)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(CurrentToken));

            _OperadorID = OperadorID;
            _Senha = Senha;
            _ConfirmaSenha = ConfirmaSenha;
            _CurrentToken = CurrentToken;
        }


        #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            AutenticacaoFlags Flags = (AutenticacaoFlags)Skeleton.Token.Flags;
            Flags &= ~AutenticacaoFlags.REQUER_TROCAR_SENHA;

            var Tk = TokenManager.AlterarFlags(Sistema.Configs.Auth.CryptoKey, Skeleton.Token, (byte)Flags);
            if (!Tk) return Tk.To<ResultSet>();

            var Ret = new ResultSet();
            Ret.Adicionar("Token", Tk.Retorno);

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        #endregion

        public async Task CarregarOperador()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(CarregarOperador));

            Skeleton.ContaOperador = await DServices.Identidades.ObterContaDeOperador(_OperadorID).IgnoreCtx();
            if (Skeleton.ContaOperador is null) SetErro(new NotFoundException("Operador não encontrado"));

        }

        public void ValidarRequisitos()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarRequisitos));
            CheckExec(nameof(CarregarOperador));

            if (!_Senha.Equals(_ConfirmaSenha))
            {
                SetErro(new InvalidOperationException("Senha não confirmada"));
                return;
            }

            if (_Senha.Length < 8)
            {
                SetErro(new InvalidOperationException("Senha muito curta"));
                return;
            }

            //Checa se o token é válido e do usuário.

            var TkRet = TokenManager.Parse(Sistema.Configs.Auth.CryptoKey, _CurrentToken);
            if (!TkRet || TkRet.Retorno.UsuarioID != _OperadorID)
            {
                SetErro(new InvalidOperationException("Token inválido"));
                return;
            }

            Skeleton.Token = TkRet.Retorno;
        }

        public async Task AlterarSenha()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(AlterarSenha));
            CheckExec(nameof(ValidarRequisitos));

            var Hash = Pnukee.Auth.AuthService.GerarNovoHashDeSenha(Skeleton.ContaOperador.Username, _Senha);
            var Ret = await DServices.Identidades.AlterarSenha(_OperadorID, Hash).IgnoreCtx();
            if (!Ret) SetErro(new InvalidOperationException("Erro alterando a senha", Ret.Exception));

        }
    }
}

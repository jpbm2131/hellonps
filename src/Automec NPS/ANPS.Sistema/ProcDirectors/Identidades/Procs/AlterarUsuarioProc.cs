using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades.Procs
{
    internal class AlterarUsuarioProc : DirectorProcessadorBase<AlterarUsuarioProc.SkeletonObj, ResultSet>
    {
        private readonly UsuarioData _UsuarioData;
        private readonly int _CurrentOperadorID;
        private readonly ClassesDeAcesso _ClasseOperadorAtual;
        private readonly bool _EhOperacaoGestao;

        internal class SkeletonObj : SkeletonBase
        {
            public AssociacaoOperadorClienteReg Associacao { get; set; }
        }

        public AlterarUsuarioProc(Sistema Sistema, UsuarioData UsuarioData, int CurrentOperadorID, ClassesDeAcesso ClasseOperadorAtual) : base(Sistema, new SkeletonObj())
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(CurrentOperadorID);
            _UsuarioData = UsuarioData ?? throw new ArgumentNullException(nameof(UsuarioData));
            _CurrentOperadorID = CurrentOperadorID;
            _ClasseOperadorAtual = ClasseOperadorAtual;
            _EhOperacaoGestao = _ClasseOperadorAtual > ClassesDeAcesso.MASTER;

        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            var Ret = new ResultSet();

            Ret.Adicionar("Operador", new
            {
                _UsuarioData.RegistroID,
                _UsuarioData.Nome,
                _UsuarioData.ClasseDeAcesso,
                Username = _UsuarioData.Username.ToLowerInvariant()
            });

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        #endregion

        public async Task ValidarDados()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ValidarDados));

            var Associacao = await DServices.Identidades.ObterAssociacao(_UsuarioData.ClienteID, _UsuarioData.RegistroID).IgnoreCtx();
            if (Associacao is null)
            {
                SetErro(new NotFoundException("Usuário não encontrado"));
                return;
            }

            if (!_EhOperacaoGestao)
            {

                if (Associacao.ClassesDeAcesso == ClassesDeAcesso.MASTER)
                {

                    if (_UsuarioData.ClasseDeAcesso != ClassesDeAcesso.MASTER)
                    {
                        SetErro(new BadRequestException("Este usuário não aceita troca de perfil"));
                        return;
                    }

                    if (_UsuarioData.PermissoesIDs.Length > 0)
                    {
                        SetErro(new BadRequestException("Este usuário não aceita definição de permissões"));
                        return;

                    }

                    if (_UsuarioData.ProibicoesIDs.Length > 0)
                    {
                        SetErro(new BadRequestException("Este usuário não aceita definição de proibições"));
                        return;
                    }


                }

            }


            if (_UsuarioData.ClasseDeAcesso >= _ClasseOperadorAtual &&
                _ClasseOperadorAtual < ClassesDeAcesso.TECNICO)
            {
                SetErro(new BadRequestException("Não é permitido definir uma classe de acesso igual ou superior a classe de acesso do usuário logado"));
                return;
            }

            var EhSelfEdit = _UsuarioData.RegistroID.Equals(_CurrentOperadorID);

            if (EhSelfEdit)
            {
                if (_UsuarioData.Bloqueado)
                {
                    SetErro(new BadRequestException("Não é permitido o auto bloqueio"));
                    return;
                }

                if (_UsuarioData.ClasseDeAcesso != _ClasseOperadorAtual)
                {
                    SetErro(new BadRequestException("Não é permitido mudar sua própria classe de acesso"));
                    return;
                }

                if (!CompararPermissoes(Associacao.Permissoes, _UsuarioData.PermissoesIDs))
                {
                    SetErro(new BadRequestException("Não é permitido mudar suas próprias permissões"));
                    return;
                }

                if (!CompararPermissoes(Associacao.Proibicoes, _UsuarioData.ProibicoesIDs))
                {
                    SetErro(new BadRequestException("Não é permitido mudar suas próprias proibições"));
                    return;
                }
            }

            Skeleton.Associacao = Associacao;

        }
        private bool CompararPermissoes(byte[] A, byte[] B)
        {
            if (A == null || B == null) return false;
            if (A.Length != B.Length) return false;

            var AOrdenada = A.OrderBy(X => X).ToArray();
            var BOrdenada = B.OrderBy(X => X).ToArray();

            return AOrdenada.SequenceEqual(BOrdenada);

        }

        public async Task SalvarOperador()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(SalvarOperador));
            CheckExec(nameof(ValidarDados));

            var Ret = await DServices.Identidades.SalvarOperador(_UsuarioData.ToOperadorReg(_UsuarioData.RegistroID));
            if (!Ret) SetErro("Ocorreu um erro salvando o usuário", Ret.Exception);

        }

        public async Task SalvarConta()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(SalvarConta));
            CheckExec(nameof(ValidarDados));

            var Ret = await DServices.Identidades.AlterarContaDeOperador(_UsuarioData.ToContaReg(_UsuarioData.RegistroID));
            if (!Ret) SetErro("Ocorreu um erro salvando a conta do usuário", Ret.Exception);

        }

        public async Task SalvarAssociacao()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(SalvarAssociacao));
            CheckExec(nameof(ValidarDados));

            var Ret = await DServices.Identidades.AlterarAssociacaoClienteOperador(_UsuarioData.ToVinculoReg(_UsuarioData.RegistroID, Skeleton.Associacao.RegistroID));
            if (!Ret) SetErro("Ocorreu um erro salvando a associação do usuário", Ret.Exception);

        }
    }

}

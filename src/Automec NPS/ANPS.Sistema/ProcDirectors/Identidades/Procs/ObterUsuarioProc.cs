using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.DTOs.Identidades;
using Pnukee.Auth.Permissoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades.Procs
{
    internal class ObterUsuarioProc : DirectorProcessadorBase<ObterUsuarioProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;
        private readonly int _UsuarioID;

        internal class SkeletonObj : SkeletonBase
        {
            public OperadorReg Operador { get; set; }
            public ContaDeOperadorReg Conta { get; set; }
            public AssociacaoOperadorClienteReg Associacao { get; set; }
        }

        public ObterUsuarioProc(Sistema Sistema, int ClienteID, int UsuarioID) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _UsuarioID = UsuarioID;
        }

        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            var Ret = new ResultSet();

            var O = Skeleton.Operador;
            var C = Skeleton.Conta;
            var A = Skeleton.Associacao;

            var PBufer = PermissoesCache
                .ObterOuInstanciar(DServices.Auth.ObterPermissoesDoSistema)
                .ObterTodasAsPermissoes()
                .Where(X => !X.Interna)
                .ToArray();

            Ret.Adicionar("Operador", new
            {
                O.RegistroID,
                O.Nome,
                C.Username,
                C.Bloqueado,
                C.UltimoAcesso,
                ClasseDeAcesso = A.ClassesDeAcesso,
                Permissoes = PBufer.Where(X => A.Permissoes.Any(Y => Y == X.PermissaoID)).Select(X => new
                {
                    X.PermissaoID,
                    X.Nome,
                    X.Grupo

                }).ToArray(),
                Proibicoes = PBufer.Where(X => A.Proibicoes.Any(Y => Y == X.PermissaoID)).Select(X => new
                {
                    X.PermissaoID,
                    X.Nome,
                    X.Grupo

                }).ToArray()

            });

            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        #endregion

        public async Task ObterOperador()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterOperador));
            //CheckExec(nameof());

            Skeleton.Operador = await DServices.Identidades.ObterOperador(_UsuarioID).IgnoreCtx();
            if (Skeleton.Operador is null) SetErro(new NotFoundException("Operador não encontrado"));
        }

        public async Task ObterContaDeOperador()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterOperador));
            CheckExec(nameof(ObterOperador));

            Skeleton.Conta = await DServices.Identidades.ObterContaDeOperador(_UsuarioID).IgnoreCtx();

        }

        public async Task ObterAssociacao()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterAssociacao));
            CheckExec(nameof(ObterOperador));

            Skeleton.Associacao = await DServices.Identidades.ObterAssociacao(_ClienteID, _UsuarioID).IgnoreCtx();
            if (Skeleton.Associacao is null) SetErro(new NotFoundException("Operador não encontrado"), "O operador #{_OperadorID} não está associao ao cliente #{ClienteID}", _UsuarioID, _ClienteID);
        }
    }
}

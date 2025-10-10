using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Estrutural
{
    internal class AssociacaoUsuarioProc : DirectorProcessadorBase<AssociacaoUsuarioProc.SkeletonObj, bool>
    {
        private readonly int _ClienteID;
        private readonly int _DepartamentoID;
        private readonly int _UsuarioID;
        private readonly bool _EhGestor;

        internal class SkeletonObj : SkeletonBase
        {
            public DepartamentoReg DeptoReg { get; set; }
        }

        public AssociacaoUsuarioProc(Sistema Sistema, int ClienteID, int DepartamentoID, int UsuarioID, bool EhGestor) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _DepartamentoID = DepartamentoID;
            _UsuarioID = UsuarioID;
            _EhGestor = EhGestor;
        }


        #region Overrides of DirectorProcessadorBase<SkeletonObj,bool>

        protected override RetornoDeOperacao<bool> ObterResultadoInterno()
        {
            return new RetornoDeOperacao<bool>(true);
        }

        #endregion

        public async Task ObterDepartamentoReg()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterDepartamentoReg));

            Skeleton.DeptoReg = await DServices.Estrutural.ObterDepartamento(_DepartamentoID);
            if (Skeleton.DeptoReg is null) SetErro(new NotFoundException("Departamento não encontrado"));

        }

        public async Task ConfirmarCliente()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterDepartamentoReg));

            var DonoID = await DServices.Estrutural.ObterProprietarioIDDoDepartamento(_DepartamentoID);
            if (DonoID != _ClienteID) SetErro(new NotFoundException("Departamento não encontrado"), "O clienteid da sessão diverge do cliente dono do departamento");

        }

        public async Task ConfirmarOperador()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ConfirmarOperador));

            var OperadorOk = await DServices.Estrutural.ConfirmarOperadorMapeado(_UsuarioID, _ClienteID);
            if (!OperadorOk) SetErro(new NotFoundException("Usuário não encontrado"), "O operador não está mapeado para o cliente ou não existe");

        }

        public async Task MapearOperador()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ConfirmarOperador));

            var Ret = await DServices.Estrutural.MapearOperador(_DepartamentoID, _UsuarioID, _EhGestor).IgnoreCtx();
            if (!Ret) SetErro(Ret.Exception);

        }

        public async Task RemoverMapeamentoDeOperador()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ConfirmarOperador));

            var Ret = await DServices.Estrutural.DesmapearOperador(_DepartamentoID, _UsuarioID).IgnoreCtx();
            if (!Ret) SetErro(Ret.Exception);

        }
    }
}

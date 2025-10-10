using ANPS.Lib.Extensoes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Estrutural
{
    internal class AssociacaoUsuarioDirector : DirectorBase<AssociacaoUsuarioProc, bool>
    {
        private int _ClienteID;
        private int _DepartamentoID;
        private int _UsuarioID;
        private bool _EhGestor;
        private bool _EhAssociacao;

        public AssociacaoUsuarioDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<AssociacaoUsuarioProc,bool>

        protected override AssociacaoUsuarioProc InstanciarProcessador()
        {
            return new AssociacaoUsuarioProc(Sistema, _ClienteID, _DepartamentoID, _UsuarioID, _EhGestor);
        }

        protected override async Task<RetornoDeOperacao<bool>> Execute()
        {
            using var CN = DServices.InicarConexaoDeLote();

            await Proc.ObterDepartamentoReg().IgnoreCtx();
            await Proc.ConfirmarCliente().IgnoreCtx();
            await Proc.ConfirmarOperador().IgnoreCtx();

            if (_EhAssociacao)
            {
                await Proc.MapearOperador().IgnoreCtx();
            } else
            {
                await Proc.RemoverMapeamentoDeOperador().IgnoreCtx();
            }


            // ReSharper disable once MethodHasAsyncOverload
            return Proc.ObterResultado();
        }

        #endregion

        public Task<RetornoDeOperacao<bool>> AssociarUsuario(int ClienteID, int DepartamentoID, int UsuarioID, bool EhGestor)
        {
            _EhAssociacao = true;

            _ClienteID = ClienteID;
            _DepartamentoID = DepartamentoID;
            _UsuarioID = UsuarioID;
            _EhGestor = EhGestor;

            return ProcessarInterno();

        }

        public Task<RetornoDeOperacao<bool>> DesassociarUsuario(int ClienteID, int DepartamentoID, int UsuarioID)
        {
            _EhAssociacao = false;

            _ClienteID = ClienteID;
            _DepartamentoID = DepartamentoID;
            _UsuarioID = UsuarioID;

            return ProcessarInterno();
        }
    }
}

using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Sistema.ProcDirectors.Identidades.Procs;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Identidades
{
    internal class AdicionarUsuarioDirector : DirectorBase<AdicionarUsuarioProc, ResultSet>
    {
        private UsuarioData _UsuarioData;

        public AdicionarUsuarioDirector(Sistema Sistema) : base(Sistema)
        {
        }

        #region Overrides of DirectorBase<AdicionarUsuarioProc,ResultSet>

        protected override AdicionarUsuarioProc InstanciarProcessador()
        {
            return new AdicionarUsuarioProc(Sistema, _UsuarioData);
        }

        protected override async Task<RetornoDeOperacao<ResultSet>> Execute()
        {

            Proc.Transacionar(); //O controle é feito automaticamente

            await Proc.ValidarUsername().IgnoreCtx();
            await Proc.SalvarNovoUsuario().IgnoreCtx();
            await Proc.CriarContaDeUsuario().IgnoreCtx();
            await Proc.AssociarUsuarioCliente().IgnoreCtx();
            Proc.EnviarEmailInicial();

            return await Proc.ObterResultadoAsync();

        }

        public Task<RetornoDeOperacao<ResultSet>> AdicionarUsuario(UsuarioData UsuarioData)
        {
            _UsuarioData = UsuarioData;
            return ProcessarInterno();
        }

        #endregion
    }
}

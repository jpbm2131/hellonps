using ANPS.Data.Auth;
using ANPS.Data.Campanhas;
using ANPS.Data.Estrutural;
using ANPS.Data.Identidades;
using ANPS.Data.NPS;
using ANPS.Data.Pesquisas;
using ANPS.Shared.Conectores;
using Pnukee.Framework.Net.Data.BD;
using Serilog;

namespace ANPS.Data
{
    public class DataServices : IDisposable
    {
        private readonly ILogger _Logger;
        private readonly Conectores _Conectores;
        private readonly BDConector _BDConector;
        private AuthDataLayer _AuthDataLayer;
        private BDConexaoControle _CNControle;
        private EstruturalDataLayer _EstruturalDataLayer;
        private IdentidadesDataLayer _IdentidadesDataLayer;
        private CampanhasDataLayer _CampanhasDataLayer;
        private PesquisasDataLayer _PesquisasDataLayer;
        private NPSDataLayer _NPSDataLayer;

        public DataServices(ILogger Logger, Conectores Conectores)
        {
            _Logger = Logger;
            _Conectores = Conectores;
            _BDConector = Conectores.BDConector;
        }

        public AuthDataLayer Auth => _AuthDataLayer ??= new AuthDataLayer(_Conectores, _Logger);
        public EstruturalDataLayer Estrutural => _EstruturalDataLayer ??= new EstruturalDataLayer(_Conectores, _Logger);
        public IdentidadesDataLayer Identidades => _IdentidadesDataLayer ??= new IdentidadesDataLayer(_Conectores, _Logger);
        public CampanhasDataLayer Campanhas => _CampanhasDataLayer ??= new CampanhasDataLayer(_Conectores, _Logger);
        public PesquisasDataLayer Pesquisas => _PesquisasDataLayer ??= new PesquisasDataLayer(_Conectores, _Logger);
        public NPSDataLayer NPS => _NPSDataLayer ??= new NPSDataLayer(_Conectores, _Logger);


        public IDisposable InicarConexaoDeLote()
        {
            if (_BDConector.EmConexaoDeLote) return _BDConector.Conectar();
            _CNControle = _BDConector.Conectar();
            return _CNControle;
        }

        public void FinalizarConexaoDeLote(BDConexaoControle Controle)
        {
            _BDConector.Desconectar(Controle);
            _CNControle = null;
        }

        #region IDisposable

        public void Dispose()
        {
            _CNControle?.Dispose();
        }

        #endregion

        public IDisposable IniciarConexaoDeLote()
        {
            return _BDConector.Conectar();
        }
        public BDTransContole IniciarTransacao()
        {
            var Ret = _BDConector.IniciarTransacao();
            if (!Ret.ControladorPrimario) return new BDTransContole(Ret, null);

            using var TID = this.IniciarConexaoDeLote();
            return new BDTransContole(Ret, TID);
        }

        public void FinalizarTransacao(BDTransContole BDControle, bool Confirmar)
        {
            var TControle = BDControle.OriginalControl;

            if (!TControle.ControladorPrimario) return;
            if (Confirmar) TControle.Confirmar();
            if (!Confirmar) TControle.Cancelar();

        }
    }

    public class BDTransContole : IDisposable
    {
        public BDTransacaoControle OriginalControl { get; }
        public IDisposable CnLoteControle { get; }

        public BDTransContole(BDTransacaoControle OriginalControl, IDisposable CnLoteControle)
        {
            this.OriginalControl = OriginalControl;
            this.CnLoteControle = CnLoteControle;

        }

        #region IDisposable

        public void Dispose()
        {
            OriginalControl?.Dispose();
            CnLoteControle?.Dispose();
        }

        #endregion

        public void CancelarTransacao()
        {
            if (!OriginalControl.ControladorPrimario) return;
            OriginalControl.Cancelar();
        }

        public void ConfirmarTransacao()
        {
            if (!OriginalControl.ControladorPrimario) return;
            OriginalControl.Confirmar();
        }

        public void Finalizar(bool Confirmar)
        {
            if (Confirmar) this.ConfirmarTransacao();
            if (!Confirmar) this.CancelarTransacao();
        }
    }

}

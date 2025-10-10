namespace ANPS.Sistema.Services
{
    public class Services
    {
        private readonly Sistema _Sistema;
        private AuthService _AuthService;
        private EstruturalService _EstruturalSvc;
        private CampanhasService _CampanhasSvc;
        private PesquisasService _PesquisasSvc;
        private NPSService _NPSSvc;
        private IdentidadesService _IdentidadesSvc;
        private ClientesService _ClientesSvc;

        public Services(Sistema Sistema)
        {
            _Sistema = Sistema;
        }

        public AuthService Auth => _AuthService ??= new AuthService(_Sistema);
        public EstruturalService Estrutural => _EstruturalSvc ??= new EstruturalService(_Sistema);
        public CampanhasService Campanhas => _CampanhasSvc ??= new CampanhasService(_Sistema);
        public PesquisasService Pesquisas => _PesquisasSvc ??= new PesquisasService(_Sistema);
        public NPSService NPS => _NPSSvc ??= new NPSService(_Sistema);
        public IdentidadesService Identidades => _IdentidadesSvc ??= new IdentidadesService(_Sistema);
        public ClientesService Clientes => _ClientesSvc ??= new ClientesService(_Sistema);
    }
}

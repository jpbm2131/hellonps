using Microsoft.Extensions.Configuration;


namespace ANPS.Sistema.Configs
{
    public class Configs
    {
        private readonly IConfiguration _Configurations;
        private ConexoesConfigs _ConexoesConfigs;
        private string _AppNome;
        private AuthConfigs _AuthConfigs;
        private CampanhasConfigs _CampanhasConfigs;
        private PesquisasConfigs _PesquisasConfigs;
        private IntegracoesConfigs _IntegracoesConfigs;
        private GeraisConfigs _GeraisConfigs;
        private EmailConfigs _EmailConfigs;

        public Configs(IConfiguration Configurations)
        {
            _Configurations = Configurations;
            this.AppNome = Configurations.GetValue<string>("AppNome");
        }

        public AuthConfigs Auth => _AuthConfigs ??= new AuthConfigs(_Configurations);
        public ConexoesConfigs Conexoes => _ConexoesConfigs ??= new ConexoesConfigs(_Configurations);
        public CampanhasConfigs Campanhas => _CampanhasConfigs ??= new CampanhasConfigs(_Configurations);
        public PesquisasConfigs Pesquisas => _PesquisasConfigs ??= new PesquisasConfigs(_Configurations);
        public IntegracoesConfigs Integracoes => _IntegracoesConfigs ??= new IntegracoesConfigs(_Configurations);
        public GeraisConfigs Gerais => _GeraisConfigs ??= new GeraisConfigs(_Configurations);
        public EmailConfigs Email => _EmailConfigs ??= new EmailConfigs(_Configurations);
        public string AppNome
        {
            get
            {
                _AppNome ??= "AM NPS API";
                return _AppNome;
            }
            private set => _AppNome = value;
        }


    }
}

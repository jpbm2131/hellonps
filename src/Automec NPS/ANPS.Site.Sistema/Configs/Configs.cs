using Microsoft.Extensions.Configuration;

namespace ANPS.Site.Sistema.Configs
{
    public class Configs
    {
        private readonly IConfiguration _Configurations;
        private AuthConfigs _AuthConfigs;
        private ConexoesConfigs _ConexoesConfigs;
        private string _AppNome;
        private APIConfigs _APIConfigs;
        private GeraisConfigs _GeraisConfigs;

        public Configs(IConfiguration Configurations)
        {
            _Configurations = Configurations;
            this.AppNome = Configurations.GetValue<string>("AppNome");
        }

        public AuthConfigs Auth => _AuthConfigs ??= new AuthConfigs(_Configurations);
        public ConexoesConfigs Conexoes => _ConexoesConfigs ??= new ConexoesConfigs(_Configurations);
        public APIConfigs API => _APIConfigs ??= new APIConfigs(_Configurations);
        public GeraisConfigs Gerais => _GeraisConfigs ??= new GeraisConfigs(_Configurations);
        public string AppNome
        {
            get
            {
                _AppNome ??= "AM NPS Site";
                return _AppNome;
            }
            private set => _AppNome = value;
        }
    }

}

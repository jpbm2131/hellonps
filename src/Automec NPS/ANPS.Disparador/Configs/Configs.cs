using Microsoft.Extensions.Configuration;

namespace ANPS.Disparador.Configs
{
    internal class Configs
    {
        private readonly IConfiguration _Configurations;
        private ConexoesConfigs _ConexoesConfigs;
        private DisparosConfigs _DisparosConfigs;


        public Configs(IConfiguration Configurations)
        {
            _Configurations = Configurations;
            this.AppNome = Configurations.GetValue<string>("AppNome");
        }

        public string AppNome { get; set; }


        public ConexoesConfigs Conexoes => _ConexoesConfigs ??= new ConexoesConfigs(_Configurations);
        public DisparosConfigs Disparos => _DisparosConfigs ??= new DisparosConfigs(_Configurations);
    }
}

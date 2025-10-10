using ANPS.Lib.Loggers;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace ANPS.Lib.Bases
{
    public abstract class ConfigsBase
    {

        protected IConfiguration Configurations { get; }


        protected ConfigsBase(IConfiguration Configurations, string Section, bool AutoBind = true)
        {
            this.Configurations = Configurations;

            var LogObj = Log.Logger.CriarContexto(this.GetType());

            var SectionCfgs = Configurations.GetSection(Section);
            if (!SectionCfgs.Exists()) throw LogObj.ToFatalException(new InvalidOperationException($"Sessão de configs inexistente: {Section}"), "A sessão de configs {Section} não existe");

            try
            {
                if (AutoBind)
                {
                    SectionCfgs.Bind(this, (Opts) =>
                    {
                        Opts.BindNonPublicProperties = true;
                    });

                    LogObj.Debug("Configurações {Section} Carregadas!", Section);
                }

            } catch (Exception Ex)
            {
                LogObj.Fatal(Ex, "Ocorreu um erro efetuando o bind das configurações");
                throw;
            }


        }
    }

}

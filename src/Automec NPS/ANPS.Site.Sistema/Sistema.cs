using ANPS.Lib.Loggers;
using ANPS.Shared.DTOs.Auth;
using ANPS.Site.Sistema.Interfaces;
using ANPS.Site.Sistema.Rest;
using Pnukee.Auth.Permissoes;
using Serilog;

namespace ANPS.Site.Sistema
{
    public class Sistema
    {
        public Sistema(Configs.Configs Configs, APIService APIService, IMenuProvider MenuProvider, ILogger Logger)
        {
            this.Configs = Configs;
            this.API = APIService;
            this.MenuProvider = MenuProvider;
            this.Logger = Logger;
        }

        public Configs.Configs Configs { get; }

        public APIService API { get; }
        public IMenuProvider MenuProvider { get; }

        //public Services.Services Services => _Services ??= new Services.Services(this);
        public ILogger Logger { get; }

        public async Task<IPermissao[]> ObterPermissoesDaAPI()
        {


            var Ret = await API.GetAsync<Permissao[]>("/v1/sistema/permissoes", Configs.Auth.TechToken);
            if (!Ret) throw Log.ForContext<Sistema>().ToFatalException(Ret.Exception, "Ocorreu um erro obtendo as permissões do sistema");

            return Ret.Retorno.Cast<IPermissao>().ToArray();

        }
    }

}

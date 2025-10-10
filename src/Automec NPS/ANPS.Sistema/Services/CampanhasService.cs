using ANPS.Data.Campanhas.Filtros;
using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Sistema.ProcDirectors.Campanhas;
using ANPS.Sistema.ProcDirectors.Identidades;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Services;

public class CampanhasService : ServiceBase
{
    public CampanhasService(Sistema Sistema) : base(Sistema)
    {
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterCampanhas(int ClienteID, int UsuarioID)
    {
        var Director = new ObterCampanhasDirector(Sistema);
        return Director.ObterCampanhas(ClienteID, UsuarioID);
    }

    public async Task<RetornoDeOperacao<Campanha>> CriarCampanha(Campanha Campanha)
    {
        var Ret = await DServices.Campanhas.SalvarCampanha(Campanha.ToReg()).IgnoreCtx();
        if (!Ret) return Ret.To<Campanha>();

        return new RetornoDeOperacao<Campanha>(Ret.Retorno.ToDTO());
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterCampanha(int CampanhaID, int ClienteID)
    {
        var Director = new ObterCampanhaDirector(Sistema);
        return Director.ObterCampanha(CampanhaID, ClienteID);
    }

    public Task<RetornoDeOperacao<TemplateWPP[]>> ObterTemplatesWhatsApp(int ClienteID, bool IgnorarCache)
    {
        var Director = new ObterWPPTemplatesDirector(Sistema);
        return Director.ObterTemplates(ClienteID, IgnorarCache);
    }

    public Task<RetornoDeOperacao<ResultSet>> AnalisarDisparoWPP(int ClienteID, IFormFile ArquivoDados, string TipoArquivo, string TemplateID)
    {
        var Director = new AnalisarDisparoWPPDirector(Sistema);
        return Director.AnalisarDisparo(ClienteID, ArquivoDados, TipoArquivo, TemplateID);

    }

    public Task<RetornoDeOperacao<ResultSet>> CriarDisparoWPP(int SessaoID, int OperadorID, string[] Dados, int CampanhaID, string TemplateID, DateTime Agendamento)
    {
        var Director = new CriarDisparoWPPDirector(Sistema);
        return Director.CriarDisparos(SessaoID, OperadorID, Dados, CampanhaID, TemplateID, Agendamento);
    }


    public Task<RetornoDeOperacao<ResultSet>> ObterEnviosDoDisparo(int ClienteID, int DisparoID, int Pagina)
    {
        var Director = new ObterEnviosDirector(Sistema);

        var Filtros = FiltrosDeDisparos.ObterDoDisparo(DisparoID);

        Filtros.Parciais = true;
        Filtros.Finalizados = true;

        return Director.ObterEnvios(ClienteID, Filtros, Pagina);
    }

    public async Task<RetOk> AtualizarGatilhos(int CampanhaID, int ClienteID, JToken JGatilhos)
    {
        var Director = new SalvarGatilhosDirector(Sistema);
        return (await Director.SalvarGatilhos(CampanhaID, ClienteID, JGatilhos).IgnoreCtx()).ToRetOk();
    }
}
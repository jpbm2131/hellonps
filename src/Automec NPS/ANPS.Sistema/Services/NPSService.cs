using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.NPS;
using ANPS.Sistema.ProcDirectors.NPS;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Services;

public class NPSService : ServiceBase
{
    public NPSService(Sistema Sistema) : base(Sistema)
    {
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterNPSInfo(int PesquisaID)
    {
        var Director = new ObterNPSInfoDirector(Sistema);
        return Director.ObterNPSInfo(PesquisaID);

    }


    public async Task<RetOk> SalvarRespostaNPS(Resposta Resposta)
    {
        var Director = new SalvarRespostaNPSDirector(Sistema);
        return (await Director.SalvarRespostaNPS(Resposta).IgnoreCtx()).ToRetOk();
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterNPSView(int NPSID, int ClienteID, int UsuarioID)
    {
        var Director = new GerarNPSReportDirector(Sistema);
        return Director.CriarReport(NPSID, ClienteID, UsuarioID);
    }
}
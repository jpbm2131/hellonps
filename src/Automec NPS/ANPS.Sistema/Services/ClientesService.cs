using ANPS.Lib.Bases;
using ANPS.Sistema.ProcDirectors.Clientes;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Services;

public class ClientesService : ServiceBase
{
    public ClientesService(Sistema Sistema) : base(Sistema)
    {
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterHomeDashBoard(int ClienteID)
    {
        var Director = new ObterDashHomeDirector(Sistema);
        return Director.ObterDadosDeDashboard(ClienteID);
    }
};
using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Pesquisas;
using ANPS.Sistema.ProcDirectors.Pesquisas;
using ANPS.UIBuilder;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Sistema.Services;

public class PesquisasService : ServiceBase
{
    public PesquisasService(Sistema Sistema) : base(Sistema)
    {
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterPesquisas(int ClienteID, bool IncluirArquivadas)
    {
        var Director = new ObterPesquisasDirector(Sistema);
        return Director.ObterPesquisas(ClienteID, IncluirArquivadas);
    }

    public RetornoDeOperacao<string> ObterPreviewData(string PreviewID)
    {
        return Sistema.NPSStorer.ObterPreviewData(PreviewID);
    }

    public async Task<RetornoDeOperacao<ResultSet>> CriarPesquisa(Pesquisa Pesquisa, int OperadorID)
    {

        var Reg = Pesquisa.ToReg(OperadorID);

        var Ret = await DServices.Pesquisas.SalvarPesquisa(Reg).IgnoreCtx();
        if (!Ret) return Ret.To<ResultSet>();

        var RS = new ResultSet();
        RS.Adicionar("Dados", new
        {
            PesquisaID = Ret.Retorno.RegistroID
        });


        return new RetornoDeOperacao<ResultSet>(RS);

    }
    public async Task<RetornoDeOperacao<ResultSet>> AlterarPesquisa(Pesquisa Pesquisa, int OperadorID)
    {
        var Reg = Pesquisa.ToReg(OperadorID);

        var Ret = await DServices.Pesquisas.SalvarPesquisa(Reg).IgnoreCtx();
        if (!Ret) return Ret.To<ResultSet>();

        var RS = new ResultSet();
        RS.Adicionar("Dados", new
        {
            PesquisaID = Ret.Retorno.RegistroID
        });


        return new RetornoDeOperacao<ResultSet>(RS);
    }
    public async Task<RetornoDeOperacao<ResultSet>> ObterPesquisa(int PesquisaID, int ClienteID)
    {
        using var CN = DServices.InicarConexaoDeLote();

        var Reg = await DServices.Pesquisas.ObterPesquisa(PesquisaID).IgnoreCtx();
        if (Reg is null) return new RetornoDeOperacao<ResultSet>(new NotFoundException("Pesquisa não encontrada"));

        if (!Reg.ClienteID.Equals(ClienteID)) return new RetornoDeOperacao<ResultSet>(new NotFoundException("Pesquisa não encontrada"));

        var Ret = new ResultSet();
        Ret.Adicionar("Pesquisa", Reg.ToDTO());

        var RetOpers = (await DServices.Identidades.ObterOperadores([Reg.CriacaoOperadorID, Reg.RevisaoOperadorID]).IgnoreCtx())
            .Select(X => new ObjetoNomeIndex(X.RegistroID, X.Nome)).ToArray();

        var Criador = RetOpers.FirstOr(X => X.RegistroID.Equals(Reg.CriacaoOperadorID), new ObjetoNomeIndex(0, "N/D"));
        var Revisor = RetOpers.FirstOr(X => X.RegistroID.Equals(Reg.RevisaoOperadorID), new ObjetoNomeIndex(0, "N/D"));

        Ret.Adicionar("Audit", new
        {
            CriadoPor = Criador,
            Revisor,
            DataCriacao = Reg.Criacao,
            DataRevisao = Reg.UltimaRevisao
        });

        return new RetornoDeOperacao<ResultSet>(Ret);

    }


    public async Task<RetornoDeOperacao<ResultSet>> ObterSimulacao(int PesquisaID, int ClienteID)
    {

        using var CN = DServices.InicarConexaoDeLote();

        var Reg = await DServices.Pesquisas.ObterPesquisa(PesquisaID).IgnoreCtx();
        if (Reg is null) return new RetornoDeOperacao<ResultSet>(new NotFoundException("Pesquisa não encontrada"));

        if (!Reg.ClienteID.Equals(ClienteID)) return new RetornoDeOperacao<ResultSet>(new NotFoundException("Pesquisa não encontrada"));

        var Html = SimulacaoComposer.CriarSimulacao(JArray.Parse(Reg.JsonEtapas)).Retorno;

        var Ret = new ResultSet();

        var Logo = (Reg.Logo.SafeAny()) ? Convert.ToBase64String(Reg.Logo) : null;

        Ret.Adicionar("Pesquisa", new
        {
            Reg.RegistroID,
            Logo,
            Reg.LogoMime,
            Reg.TextoRodape
        });
        Ret.Adicionar("HtmlEtapas", Html);

        return new RetornoDeOperacao<ResultSet>(Ret);

    }
}
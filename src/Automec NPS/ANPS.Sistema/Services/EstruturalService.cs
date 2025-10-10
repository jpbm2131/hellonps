using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Estrutural;
using ANPS.Sistema.ProcDirectors.Estrutural;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Services;

public class EstruturalService : ServiceBase
{
    public EstruturalService(Sistema Sistema) : base(Sistema)
    {
    }


    public async Task<ResultSet> ObterEstabelecimentos(int ClienteID, int OperadorID, bool Escopado)
    {
        EstabelecimentoReg[] Ret;

        var RSet = new ResultSet();

        if (Escopado)
        {
            var DptosMap = await DServices.Estrutural.ObterDepartamentosDoOperador(OperadorID).IgnoreCtx();

            if (DptosMap.Length == 0)
            {
                RSet.Adicionar("Estabelecimentos", Array.Empty<object>());
                return RSet;
            }

            Ret = await DServices.Estrutural.ObterEstabelecimentosDosDepartamentos(DptosMap.Select(X => X.DepartamentoID).Distinct().ToArray()).IgnoreCtx();
            Ret = Ret.Where(X => X.ClienteID.Equals(ClienteID)).ToArray();

        }
        else
        {
            Ret = await DServices.Estrutural.ObterEstabelecimentos(ClienteID).IgnoreCtx();
        }

        RSet.Adicionar("Estabelecimentos", Ret.Select(X => new
        {
            X.RegistroID,
            X.Nome
        }));

        return RSet;
    }

    public async Task<RetornoDeOperacao<ResultSet>> AdicionarEstabelecimento(int ClienteID, string Nome)
    {
        var Reg = new EstabelecimentoReg()
        {
            Nome = Nome,
            ClienteID = ClienteID
        };

        var Ret = await DServices.Estrutural.SalvarEstabelecimento(Reg).IgnoreCtx();
        if (!Ret) return Ret.To<ResultSet>();

        var RSet = new ResultSet();

        RSet.Adicionar("Estabelecimento", new
        {
            Reg.RegistroID,
            Reg.Nome
        });

        return new RetornoDeOperacao<ResultSet>(RSet);
    }

    public async Task<RetornoDeOperacao<ResultSet>> ObterDepartamentos(int ClienteID, int EstabelecimentoID)
    {
        using var Cn = DServices.InicarConexaoDeLote();

        var EstabReg = await DServices.Estrutural.ObterEstabelecimento(EstabelecimentoID).IgnoreCtx();
        if (EstabReg is null || EstabReg.ClienteID != ClienteID) return new RetornoDeOperacao<ResultSet>(new NotFoundException("Estabelecimento não encontrado"));

        var Ret = await DServices.Estrutural.ObterDepartamentos(EstabelecimentoID).IgnoreCtx();

        var RSet = new ResultSet();

        RSet.Adicionar("Departamentos", Ret.OrderBy(X => X.Nome).Select(X => new
        {
            X.RegistroID,
            X.Nome,
            X.Ativo
        }));

        return new RetornoDeOperacao<ResultSet>(RSet);

    }

    public async Task<RetornoDeOperacao<ResultSet>> AdicionarDepartamento(int ClienteID, int EstabelecimentoID, string Nome)
    {
        using var Cn = DServices.InicarConexaoDeLote();

        var EstabReg = await DServices.Estrutural.ObterEstabelecimento(EstabelecimentoID).IgnoreCtx();
        if (EstabReg is null || EstabReg.ClienteID != ClienteID) return new RetornoDeOperacao<ResultSet>(new NotFoundException("Estabelecimento não encontrado"));

        var Reg = new DepartamentoReg()
        {
            Nome = Nome,
            EstabelecimentoID = EstabelecimentoID
        };

        var Ret = await DServices.Estrutural.SalvarDepartamento(Reg).IgnoreCtx();
        if (!Ret) return Ret.To<ResultSet>();

        var RSet = new ResultSet();

        RSet.Adicionar("Departamento", new
        {
            Reg.RegistroID,
            Reg.Nome,
        });

        return new RetornoDeOperacao<ResultSet>(RSet);


    }

    public Task<RetornoDeOperacao<ResultSet>> ObterDepartamento(int ClienteID, int DepartamentoID)
    {
        var Director = new ObterDptoDirector(Sistema);
        return Director.ObterDepartamento(ClienteID, DepartamentoID);
    }
    public async Task<RetOk> AssociarUsuario(int ClienteID, int DepartamentoID, int UsuarioID, bool EhGestor)
    {
        var Director = new AssociacaoUsuarioDirector(Sistema);
        return (await Director.AssociarUsuario(ClienteID, DepartamentoID, UsuarioID, EhGestor).IgnoreCtx()).ToRetOk();
    }
    public async Task<RetOk> DesassociarUsuario(int ClienteID, int DepartamentoID, int UsuarioID)
    {
        var Director = new AssociacaoUsuarioDirector(Sistema);
        return (await Director.DesassociarUsuario(ClienteID, DepartamentoID, UsuarioID).IgnoreCtx()).ToRetOk();
    }

    public Task<RetOk> AlterarDepartamento(int ClienteID, int EstabelecimentoID, int DepartamentoID, string Nome)
    {
        return DServices.Estrutural.AlterarDepartamento(ClienteID, EstabelecimentoID, DepartamentoID, Nome);
    }

    public Task<RetOk> AlterarEstabelecimento(int ClienteID, int EstabelecimentoID, string Nome)
    {
        return DServices.Estrutural.AlterarEstabelecimento(ClienteID, EstabelecimentoID, Nome);
    }



}
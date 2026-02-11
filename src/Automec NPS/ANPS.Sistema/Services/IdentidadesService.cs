using ANPS.Lib.Bases;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Identidades;
using ANPS.Shared.Sessao;
using ANPS.Sistema.ProcDirectors.Identidades;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.Services;

public class IdentidadesService : ServiceBase
{
    public IdentidadesService(Sistema Sistema) : base(Sistema)
    {
    }

    public async Task<ResultSet> ObterOperadores(int ClienteID, ClassesDeAcesso ClasseReferencia)
    {
        using var CN = DServices.InicarConexaoDeLote();

        var Opers = (await DServices.Identidades.ObterTodosOsOperadores(ClienteID).IgnoreCtx());
        var Associacoes = await DServices.Identidades.ObterTodasAssociacoesDoCliente(ClienteID).IgnoreCtx();

        var OpersRet = Opers.Select(X =>
        {
            var Oper = Associacoes.FirstOrDefault(Y => Y.OperadorID.Equals(X.RegistroID));

            return new
            {
                X.RegistroID,
                X.Nome,
                ClasseDeAcesso = Oper?.ClassesDeAcesso ?? Shared.Sessao.ClassesDeAcesso.USUARIO,
                Bloqueado = Oper?.AssociacaoBloqueada ?? true,
            };
        }).Where(X => X.ClasseDeAcesso <= ClasseReferencia).ToArray();

        var Ret = new ResultSet();
        Ret.Adicionar("Operadores", OpersRet);


        return Ret;
    }

    public async Task<ExclusividadesUsername> ValidarUsernameUnico(int ClienteID, string Username, int IgnorarParaID)
    {
        var Operador = await DServices.Auth.ObterContaDoOperadorPeloUsername(Username, IgnorarParaID).IgnoreCtx();
        if (Operador is null) return ExclusividadesUsername.UNICO;

        var Associacoes = await DServices.Auth.ObterAssociacoesDoOperador(Operador.RegistroID);
        if (Associacoes.Any(X => X.ClienteID.Equals(ClienteID))) return ExclusividadesUsername.DUPLICADO_CLIENTE;

        return ExclusividadesUsername.DUPLICADO_GLOBAL;

    }

    public Task<RetornoDeOperacao<ResultSet>> AdicionarUsuario(UsuarioData UsuarioData)
    {
        var Director = new AdicionarUsuarioDirector(Sistema);
        return Director.AdicionarUsuario(UsuarioData);
    }

    public Task<RetornoDeOperacao<ResultSet>> ObterUsuario(int ClienteID, int UsuarioID)
    {
        var Director = new ObterUsuarioDirector(Sistema);
        return Director.ObterUsuario(ClienteID, UsuarioID);
    }

    public Task<RetornoDeOperacao<ResultSet>> AlterarUsuario(UsuarioData UsuarioData, int SessaoOperadorID, ClassesDeAcesso SessaoClasseDeAcesso)
    {
        var Director = new AlterarUsuarioDirector(Sistema);
        return Director.AlterarUsuario(UsuarioData, SessaoOperadorID, SessaoClasseDeAcesso);
    }

    public Task<RetornoDeOperacao<ResultSet>> ResetSenha(int OperadorID, int SolicitanteID, int ClienteID)
    {
        var Director = new ResetSenhaDirector(Sistema);
        return Director.ResetSenha(OperadorID, SolicitanteID, ClienteID);
    }
}
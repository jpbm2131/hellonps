
using ANPS.Lib.Bases;
using ANPS.Sistema.ProcDirectors.Auth;
using Pnukee.Auth.Permissoes;
using Pnukee.Framework.Net;
using SessoesCache = ANPS.Sistema.Sessao.SessoesCache;

namespace ANPS.Sistema.Services;

public class AuthService : ServiceBase
{
    public AuthService(Sistema Sistema) : base(Sistema)
    {
    }

    public Task<RetornoDeOperacao<Sessao.Sessao>> EfetuarLogin(string Usuario, string Senha, SessoesCache SessoesCache)
    {
        var Director = new LoginDirector(Sistema, SessoesCache);
        return Director.EfetuarLogin(Usuario, Senha);
    }

    public Task<RetornoDeOperacao<Sessao.Sessao>> AlterarClienteAcesso(Sessao.Sessao CurSessao, int ClienteID, SessoesCache SessoesCache)
    {
        var Director = new SeletorClienteDirector(Sistema, SessoesCache);
        return Director.AlterarClienteAcesso(CurSessao, ClienteID);
    }

    public Task<IPermissao[]> ObterPermissoesDoSistema() => DServices.Auth.ObterPermissoesDoSistema();
    public Task<IReadOnlyObjetoNomeIndex[]> ObterEscoposDoOperador(int OperadorID) => DServices.Auth.ObterEscoposDoOperador(OperadorID);

    public Task<RetornoDeOperacao<ResultSet>> AlterarSenha(int RegistroID, string Senha, string Confirmacao, string CurrentToken)
    {
        var Director = new AlterarSenhaDirector(Sistema);
        return Director.AlterarSenha(RegistroID, Senha, Confirmacao, CurrentToken);
    }
}
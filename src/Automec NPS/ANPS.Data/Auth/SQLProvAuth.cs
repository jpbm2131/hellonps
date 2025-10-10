using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace ANPS.Data.Auth;

internal static class SQLProvAuth
{
    public static ISQLProvider ObterContaDoOperadorPeloUsername(SQLSelectBuilder SQLBuilder, string Usuario, int IgnorarParaID)
    {
        SQLBuilder.Tabela = "vw_operadores_contas";
        SQLBuilder.AdicionarFiltro("username", Comparadores.IGUAL, Usuario.ToLowerInvariant());
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.DIFERENTE, IgnorarParaID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterAssociacoesDoOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {

        SQLBuilder.Tabela = "vw_associacoes_operadores_clientes";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);
        SQLBuilder.AdicionarClassificacao("cliente_nome", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;

    }

    public static string RegistrarUltimoAcessoOperador(int OperadorID)
    {
        return $"UPDATE operadores_contas SET ultimologin=now() where operadorid={OperadorID}";
    }

    public static string RegistrarUltimoAcessoAssociacao(int AssociacaoID)
    {
        return $"UPDATE operadores_clientes_map SET ultimoacesso=now() where registroid={AssociacaoID}";
    }

    public static string AtualizarPassword(int OperadorID, string NovaSenhaHash)
    {
        return $"UPDATE operadores_contas SET senha='{NovaSenhaHash}' where operadorid={OperadorID}";
    }

    public static ISQLProvider ObterPermissoesDoSistema(SQLSelectBuilder SQLBuilder)
    {
        SQLBuilder.Tabela = "permissoes";
        return SQLBuilder;
    }

    public static ISQLProvider ObterEscoposDoOperadorAtivos(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "vw_associacoes_operadores_clientes";
        SQLBuilder.Colunas = "clienteid,cliente_nome";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);
        SQLBuilder.AdicionarFiltro("associacao_bloqueada", Comparadores.IGUAL, false);
        SQLBuilder.AdicionarFiltro("cliente_bloqueado", Comparadores.IGUAL, false);
        SQLBuilder.AdicionarClassificacao("cliente_nome", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }

    public static ISQLProvider ObterContasDosOperadores(SQLSelectBuilder SQLBuilder, int[] OperadoresIDs)
    {
        SQLBuilder.Tabela = "vw_operadores_contas";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.LISTADO, OperadoresIDs);

        return SQLBuilder;

    }
}
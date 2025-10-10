using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace ANPS.Data.Identidades;

internal static class SQLProv
{
    public static string ObterTodosOsOperadores(int ClienteID)
    {
        return $"""
                SELECT * FROM operadores where operadorid in (select operadorid from operadores_clientes_map where clienteid={ClienteID})
                ORDER BY nome
                """;
    }

    public static ISQLProvider ObterAssociacaoOperadorReg(SQLSelectBuilder SQLBuilder, int UsuarioID, int ClienteID)
    {
        SQLBuilder.Tabela = "vw_associacoes_operadores_clientes";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, UsuarioID);

        return SQLBuilder;
    }


    public static ISQLProvider ObterOperadores(SQLSelectBuilder SQLBuilder, int[] OperadoresIDs)
    {
        SQLBuilder.Tabela = "operadores";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.LISTADO, OperadoresIDs.Distinct().ToArray());

        return SQLBuilder;
    }

    public static ISQLProvider ObterClienteMetaData(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "clientes";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterTodasAssociacoesDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "vw_associacoes_operadores_clientes";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "operadores";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterContaDeOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "vw_operadores_contas";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterAssociacao(SQLSelectBuilder SQLBuilder, int ClienteID, int OperadorID)
    {
        SQLBuilder.Tabela = "vw_associacoes_operadores_clientes";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);
        return SQLBuilder;
    }

    public static string ObterClientesMetaDataPelosDepartamentosIDs(int[] DepartamentosIDs)
    {
        var IDs = string.Join(',', DepartamentosIDs);

        return $"""
            SELECT
              * 
            FROM
              clientes 
            WHERE
              clienteid IN (
                  SELECT clienteid FROM estabelecimentos WHERE estabelecimentoid IN (
                      SELECT estabelecimentoid FROM departamentos WHERE departamentoid IN ({IDs}) 
                  ) 
              )

            """;
    }

    public static string ObterClientesDptoMap(int[] DepartamentoIDs)
    {
        var IDs = string.Join(',', DepartamentoIDs);

        return $"""
                                               SELECT
                	estabelecimentos.clienteid, 
                	departamentos.departamentoid
                FROM
                	estabelecimentos
                	INNER JOIN
                	departamentos
                	ON 
                		estabelecimentos.estabelecimentoid = departamentos.estabelecimentoid
                WHERE 
                    departamentos.departamentoid in({IDs})
                """;

    }

    public static string AlterarSenha(int OperadorID, string HashSenha)
    {

        return $"""
            UPDATE operadores_contas SET senha='{HashSenha}', authflags=0 where operadorid={OperadorID}
            """;

    }
}
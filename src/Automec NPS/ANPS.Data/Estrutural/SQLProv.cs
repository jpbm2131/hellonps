using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace ANPS.Data.Estrutural;

internal static class SQLProv
{
    public static ISQLProvider ObterEstabelecimentos(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "estabelecimentos";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);
        SQLBuilder.AdicionarClassificacao("nome", TiposDeClassificacoes.ASCENDENTE);
        return SQLBuilder;
    }

    public static ISQLProvider ObterEstabelecimento(SQLSelectBuilder SQLBuilder, int EstabelecimentoID)
    {
        SQLBuilder.Tabela = "estabelecimentos";
        SQLBuilder.AdicionarFiltro("estabelecimentoid", Comparadores.IGUAL, EstabelecimentoID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterDepartamentos(SQLSelectBuilder SQLBuilder, int EstabelecimentoID)
    {
        SQLBuilder.Tabela = "departamentos";
        SQLBuilder.AdicionarFiltro("estabelecimentoid", Comparadores.IGUAL, EstabelecimentoID);
        return SQLBuilder;
    }

    public static ISQLProvider ObterDepartamento(SQLSelectBuilder SQLBuilder, int DepartamentoID)
    {
        SQLBuilder.Tabela = "departamentos";
        SQLBuilder.AdicionarFiltro("departamentoid", Comparadores.IGUAL, DepartamentoID);
        return SQLBuilder;
    }

    public static string ObterProprietarioIDDoDepartamento(int DepartamentoID)
    {
        return $"select clienteid::int4 from estabelecimentos where estabelecimentoid = (Select estabelecimentoid from departamentos where departamentoid={DepartamentoID})";
    }

    public static ISQLProvider ObterOperadoresMap(SQLSelectBuilder SQLBuilder, int DepartamentoID)
    {
        SQLBuilder.Tabela = "departamentos_operadores_map";
        SQLBuilder.AdicionarFiltro("departamentoid", Comparadores.IGUAL, DepartamentoID);
        return SQLBuilder;

    }

    public static string ConfirmarOperadorMapeado(int OperadorID, int ClienteID)
    {
        return $"select count(*)>0 from operadores_clientes_map where clienteid={ClienteID} and operadorid={OperadorID}";
    }

    public static string MapearOperador(int DepartamentoID, int UsuarioID, bool EhGestor)
    {
        return $"CALL sp_mapear_operador_departamento({DepartamentoID}, {UsuarioID}, {EhGestor.ToString().ToLowerInvariant()})";
    }

    public static string DesmapearOperador(int DepartamentoID, int UsuarioID)
    {
        return $"DELETE from departamentos_operadores_map where departamentoid={DepartamentoID} and operadorid={UsuarioID}";
    }

    public static ISQLProvider ObterDepartamentosDoOperador(SQLSelectBuilder SQLBuilder, int OperadorID)
    {
        SQLBuilder.Tabela = "departamentos_operadores_map";
        SQLBuilder.AdicionarFiltro("operadorid", Comparadores.IGUAL, OperadorID);

        return SQLBuilder;
    }

    public static ISQLProvider ObterDepartamentos(SQLSelectBuilder SQLBuilder, int[] DepartamentoIDs)
    {
        SQLBuilder.Tabela = "departamentos";
        SQLBuilder.AdicionarFiltro("departamentoid", Comparadores.LISTADO, DepartamentoIDs);
        return SQLBuilder;
    }

    public static ISQLProvider ObterEstabelecimentosRegDoCliente(SQLSelectBuilder SQLBuilder, int ClienteID)
    {
        SQLBuilder.Tabela = "estabelecimentos";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);
        return SQLBuilder;
    }

    public static string AlterarEstabelecimento(int ClienteID, int EstabelecimentoID, string Nome)
    {
        return $"UPDATE estabelecimentos set nome='{Saferize(Nome)}' where clienteid={ClienteID} and estabelecimentoid={EstabelecimentoID}";
    }

    private static string Saferize(string Valor)
    {
        return Valor.Replace("'", "''");
    }

    public static string AlterarDepartamento(int ClienteID, int EstabelecimentoID, int DepartamentoID, string Nome)
    {
        return $"UPDATE departamentos set nome='{Saferize(Nome)}' where estabelecimentoid={EstabelecimentoID} and departamentoid={DepartamentoID}";
    }

    public static string ObterEstabelecimentosDosDepartamentos(SQLSelectBuilder SQLBuilder, int[] DepartamentoIDs)
    {
        var Str = string.Join(',', DepartamentoIDs);

        return $"""
            SELECT
              * 
            FROM
              estabelecimentos 
            WHERE
              estabelecimentoid IN (
                SELECT
                  estabelecimentoid 
                FROM
                  departamentos 
                WHERE
              departamentoid IN ({Str}) 
              )
            """;


    }
}
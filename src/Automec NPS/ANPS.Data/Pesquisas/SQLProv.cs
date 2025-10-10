using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace ANPS.Data.Pesquisas;

internal static class SQLProv
{
    public static ISQLProvider ObterPesquisas(SQLSelectBuilder SQLBuilder, int ClienteID, bool IncluirArquivadas)
    {
        SQLBuilder.Tabela = "pesquisas";
        SQLBuilder.AdicionarFiltro("clienteid", Comparadores.IGUAL, ClienteID);

        if (!IncluirArquivadas)
        {
            SQLBuilder.AdicionarFiltro("arquivada", Comparadores.IGUAL, false);
        }

        SQLBuilder.AdicionarClassificacao("nome", TiposDeClassificacoes.ASCENDENTE);

        return SQLBuilder;
    }

    public static ISQLProvider ObterPesquisa(SQLSelectBuilder SQLBuilder, int PesquisaID)
    {
        SQLBuilder.Tabela = "pesquisas";
        SQLBuilder.AdicionarFiltro("pesquisaid", Comparadores.IGUAL, PesquisaID);
        return SQLBuilder;
    }

    public static string ObterPesquisaDaCampanha(int CampanhaID)
    {
        return $"select * from pesquisas WHERE pesquisaid = (SELECT pesquisaid from campanhas where campanhas.campanhaid={CampanhaID})";
    }
}
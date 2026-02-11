using ANPS.Data.Campanhas.Filtros;
using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Data.Campanhas
{
    internal static class SQLProv
    {
        public static ISQLProvider ObterUltimasCampanhas(SQLSelectBuilder SQLBuilder, int DepartamentoID, int Quant)
        {
            SQLBuilder.Tabela = "campanhas";
            SQLBuilder.AdicionarFiltro("departamentoid", Comparadores.IGUAL, DepartamentoID);
            SQLBuilder.AdicionarPaginacao((uint)Quant);

            SQLBuilder.AdicionarClassificacao("campanhaid", TiposDeClassificacoes.DESCENDENDE);

            return SQLBuilder;
        }

        public static ISQLProvider ObterCampanhas(SQLSelectBuilder SQLBuilder, int[] DepartamentosIDs)
        {
            SQLBuilder.Tabela = "campanhas";
            SQLBuilder.AdicionarFiltro("departamentoid", Comparadores.LISTADO, DepartamentosIDs);

            SQLBuilder.AdicionarClassificacao("campanhaid", TiposDeClassificacoes.DESCENDENDE);

            return SQLBuilder;
        }

        public static ISQLProvider ObterCampanha(SQLSelectBuilder SQLBuilder, int CampanhaID)
        {
            SQLBuilder.Tabela = "campanhas";
            SQLBuilder.AdicionarFiltro("campanhaid", Comparadores.IGUAL, CampanhaID);

            return SQLBuilder;
        }

        public static ISQLProvider ObterDisparos(SQLSelectBuilder SQLBuilder, int CampanhaID)
        {
            SQLBuilder.Tabela = "campanhas_disparos";
            SQLBuilder.AdicionarFiltro("campanhaid", Comparadores.IGUAL, CampanhaID);

            return SQLBuilder;
        }

        public static string ObterCampanhaPeloDisparo(int DisparoID)
        {
            return $"""
                SELECT * from campanhas 
                WHERE campanhaid=(
                    SELECT campanhaid from campanhas_disparos where disparoid={DisparoID}
                )
                """;
        }

        public static string AumentarFinalizados(int DisparoID, bool ReduzirParciais)
        {
            var Reducao = ReduzirParciais ? ", quantparciais=quantparciais - 1 " : string.Empty;
            return $"UPDATE campanhas_disparos set quantcompletadas=quantcompletadas + 1 {Reducao} where disparoid={DisparoID}";
        }

        public static string AumentarParciais(int DisparoID)
        {
            return $"UPDATE campanhas_disparos set quantparciais=quantparciais + 1 where disparoid={DisparoID}";
        }

        public static string ObterClienteIDDaCampanha(int CampanhaID)
        {
            return $"""
                select clienteid from estabelecimentos where estabelecimentoid = (
                select estabelecimentoid from departamentos where departamentoid = (
                SELECT departamentoid FROM "public"."campanhas" where campanhaid={CampanhaID}))

                """;
        }

        public static string ObterClienteIDDoDisparo(int DisparoID)
        {
            return $"""
                select clienteid from estabelecimentos where estabelecimentoid = (
                select estabelecimentoid from departamentos where departamentoid = (
                SELECT departamentoid FROM "public"."campanhas" where campanhaid= (
                SELECT campanhaid from campanhas_disparos where disparoid={DisparoID})))
                """;
        }

        public static ISQLProvider ObterEnvios(SQLSelectBuilder SQLBuilder, FiltrosDeDisparos Filtros, int Pagina, int QuantPorPagina)
        {
            SQLBuilder.Tabela = "campanhas_disparos_envios";

            if (Filtros.DisparoID > 0) SQLBuilder.AdicionarFiltro("disparoid", Comparadores.IGUAL, Filtros.DisparoID);
            if (Filtros.CampanhaID > 0) SQLBuilder.AdicionarFiltro("campanhaid", Comparadores.IGUAL, Filtros.DisparoID);

            if (Filtros.Status.Any()) SQLBuilder.AdicionarFiltro("status", Comparadores.LISTADO, Filtros.Status.ToArray());

            if (Pagina > 0)
            {
                SQLBuilder.AdicionarPaginacao((uint)QuantPorPagina, (uint)Pagina);
            }

            return SQLBuilder;

        }

        public static ISQLProvider ObterGatilhosDaCampanha(SQLSelectBuilder SQLBuilder, int CampanhaID)
        {
            SQLBuilder.Tabela = "campanhas_gatilhos";
            SQLBuilder.AdicionarFiltro("campanhaid", Comparadores.IGUAL, CampanhaID);

            return SQLBuilder;
        }

        public static string RemoverGatilhosOrfaos(int CampanhaID, string[] EtapaIDsDeGatilhosParaManter)
        {
            if (!EtapaIDsDeGatilhosParaManter.SafeAny()) return $"DELETE from campanhas_gatilhos where campanhaid={CampanhaID}";
            var IDs = string.Join(',', EtapaIDsDeGatilhosParaManter.Select(X => $"'{X.Replace("'", "''")}'"));
            return $"DELETE from campanhas_gatilhos where campanhaid={CampanhaID} and etapaid not in ({IDs})";
        }

        public static string RemoverGatilhos(int[] IDsParaExclusao)
        {
            var IDs = string.Join(',', IDsParaExclusao.Select(X => X.ToString()));
            return $"DELETE from campanhas_gatilhos where gatilhoid in ({IDs})";
        }

        public static ISQLProvider ObterDisparosPendentes(SQLSelectBuilder SQLBuilder)
        {
            SQLBuilder.Tabela = "campanhas_disparos_envios";
            SQLBuilder.AdicionarFiltro("status", Comparadores.IGUAL, nameof(StatusDeEnvio.AGENDADO));
            return SQLBuilder;
        }

        public static ISQLProvider ObterDisparosPelosIDs(SQLSelectBuilder SQLBuilder, int[] DisparoIDs)
        {
            SQLBuilder.Tabela = "campanhas_disparos";
            SQLBuilder.AdicionarFiltro("disparoid", Comparadores.LISTADO, DisparoIDs);
            return SQLBuilder;
        }

        public static ISQLProvider ObterCampanhasPelosIDs(SQLSelectBuilder SQLBuilder, int[] CampanhasIDs)
        {
            SQLBuilder.Tabela = "campanhas";
            SQLBuilder.AdicionarFiltro("campanhaid", Comparadores.LISTADO, CampanhasIDs);
            return SQLBuilder;
        }

        public static string RegistrarErroEnvio(int EnvioID, string ErroMensagem)
        {
            return $"""
                UPDATE campanhas_disparos_envios 
                SET 
                    disparado_em='{DateTime.Now.ToISO()}',
                    status='{nameof(StatusDeEnvio.ERRO_ENVIO)}', 
                    sendproto='{Saferize(ErroMensagem)}'
                WHERE
                    envioid={EnvioID}
                """;

        }

        private static string Saferize(string Str) => Str.Replace("'", "''");

        public static string IncrementarContadorErroDisparo(int DisparoID)
        {
            return $"UPDATE campanhas_disparos SET quanterros=quanterros+1 where disparoid={DisparoID}";
        }

        public static string RegistrarEnvioDisparado(int EnvioID, string Proto)
        {
            return $"""
                    UPDATE campanhas_disparos_envios 
                    SET 
                        disparado_em='{DateTime.Now.ToISO()}',
                        status='{nameof(StatusDeEnvio.DISPARADO)}', 
                        sendproto='{Saferize(Proto)}'
                    WHERE
                        envioid={EnvioID}
                    """;

        }


        public static string ObterNPSDasCampanhas(int ClienteID)
        {

            return $"""
                SELECT
                    nps_sessoes.campanhaid,
                    ROUND(AVG(nota_nps), 2)::int4 AS nps_geral
                FROM nps_sessoes
                INNER JOIN vw_campanhas_clientes v on v.campanhaid = nps_sessoes.campanhaid
                WHERE 
                nota_nps is not null 
                AND v.clienteid = {ClienteID}
                GROUP BY nps_sessoes.campanhaid
                """;

        }

        public static string ObterTotalDisparosDasCampanhas(int ClienteID)
        {
            return $"""
                    SELECT
                      campanhas_disparos.campanhaid,
                      sum (campanhas_disparos.quantdisparos)::int4 AS disparos 
                    FROM
                      campanhas_disparos
                      INNER JOIN vw_campanhas_clientes AS v ON campanhas_disparos.campanhaid = v.campanhaid 
                    WHERE
                      clienteid = {ClienteID}
                    GROUP BY campanhas_disparos.campanhaid
                    """;
        }

        public static string ObterAberturas(int ClienteID)
        {
            return $"""
                SELECT nps_sessoes.campanhaid, count(*)::int4 as aberturas  from nps_sessoes
                INNER JOIN vw_campanhas_clientes as v on v.campanhaid = nps_sessoes.campanhaid
                WHERE clienteid={ClienteID}
                GROUP BY nps_sessoes.campanhaid
                """;
        }

        public static string OberNPSDaCampanha(int CampanhaID)
        {

            return $"""
                   SELECT ROUND(AVG(nota_nps), 2)::int4 AS nps_geral
                   FROM nps_sessoes
                   WHERE nota_nps is not null 
                   AND campanhaid={CampanhaID}
                   """;

        }

        public static string ObterDadosDisparosGlobal(int ClienteID)
        {
            return $"""
                    select COALESCE( sum(cd.quantdisparos),0)::int4 as disparos, COALESCE(sum(cd.quantparciais),0)::int4 as parciais,COALESCE( sum(cd.quantcompletadas),0)::int4 as completadas from campanhas_disparos AS cd
                            INNER JOIN vw_campanhas_clientes as v ON cd.campanhaid = v.campanhaid
                            WHERE clienteid={ClienteID}
                    """;

        }

        public static string ObterNPSGlobal(int ClienteID)
        {
            return $"""
                    SELECT ROUND(AVG(nota_nps), 2)::int4 AS nps_geral
                    FROM nps_sessoes
                    INNER JOIN vw_campanhas_clientes v on v.campanhaid = nps_sessoes.campanhaid
                    WHERE nota_nps is not null 
                    AND clienteid={ClienteID}
                    """;
        }

        public static string ObterLongoDoTempo(int ClienteID)
        {

            return $"""
                   with cte  as (
                     select nota_nps, date_trunc('month', concluido_em)::date as data from nps_sessoes
                     INNER JOIN campanhas_disparos_envios on campanhas_disparos_envios.envioid = nps_sessoes.envioid
                     INNER JOIN vw_campanhas_clientes as v on nps_sessoes.campanhaid = v.campanhaid
                     WHERE nota_nps is not null 
                       AND clienteid={ClienteID} 
                       AND concluido_em >= date_trunc('month', current_date) - interval '5 months'
                       AND concluido_em < date_trunc('month', current_date) + interval '1 month'
                   ) 
                     select avg(cte.nota_nps)::int4 as nota_mes, cte.data from cte 
                     GROUP BY data
                   """;

        }

        public static string SetarDisparosDisparados(int[] DisparosIDs)
        {
            var SIDs = string.Join(',', DisparosIDs);

            return $"""
                    UPDATE campanhas_disparos set status='{nameof(StatusDeDisparos.DISPARADO).ToUpperInvariant()}'
                    WHERE disparoid in ({SIDs})
                    """;

        }

        public static ISQLProvider CalcularTotalDePaginas(SQLSelectBuilder SQLBuilder, FiltrosDeDisparos Filtros, int QuantPorPagina)
        {

            SQLBuilder.Tabela = "campanhas_disparos_envios";

            if (Filtros.DisparoID > 0) SQLBuilder.AdicionarFiltro("disparoid", Comparadores.IGUAL, Filtros.DisparoID);
            if (Filtros.CampanhaID > 0) SQLBuilder.AdicionarFiltro("campanhaid", Comparadores.IGUAL, Filtros.DisparoID);

            if (Filtros.Status.Any()) SQLBuilder.AdicionarFiltro("status", Comparadores.LISTADO, Filtros.Status.ToArray());

            SQLBuilder.AdicionarColunaDeContagem("Total");

            return SQLBuilder;

        }
    }
}
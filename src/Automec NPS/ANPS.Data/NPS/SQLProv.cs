using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.BD.SelectBuilder;

namespace ANPS.Data.NPS;

internal static class SQLProv
{
    public static ISQLProvider ObterEnvio(SQLSelectBuilder SQLBuilder, int EnvioID)
    {
        SQLBuilder.Tabela = "campanhas_disparos_envios";
        SQLBuilder.AdicionarFiltro("envioid", Comparadores.IGUAL, EnvioID);

        return SQLBuilder;
    }

    public static string SetarAbertura(int EnvioID)
    {
        return $"""
            UPDATE campanhas_disparos_envios
            SET
              ultima_abertura = now(),
              status = CASE
                         WHEN status IN ('PARCIALMENTE_RESPONDIDO','TOTALMENTE_RESPONDIDO')
                           THEN status          -- mantém
                         ELSE 'ABERTO'          -- altera
                       END
            WHERE envioid = {EnvioID};
            """;
    }

    public static string ObterSessaoNPS(int RespostaNPSID, bool AutoCriar)
    {
        if (AutoCriar)
        {
            return $"select * from fn_upsert_sessao_nps({RespostaNPSID})";
        }

        return $"select * from nps_sessoes where envioid=({RespostaNPSID})";
    }

    public static string FinalizarSessao(int SessaoID)
    {
        return $"UPDATE nps_sessoes set finalizada=true WHERE sessaoid={SessaoID}";
    }

    public static string SalvarNPSDaSessao(int SessaoID, double NPS)
    {
        return $"UPDATE nps_sessoes set nota_nps={NPS.ToNumeralString()} where sessaoid={SessaoID}";
    }
}
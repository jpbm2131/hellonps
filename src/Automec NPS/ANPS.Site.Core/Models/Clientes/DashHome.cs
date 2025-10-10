using ANPS.Lib.Bases;

namespace ANPS.Site.Core.Models.Clientes
{
    public class DashHome
    {
        public DisparosStats Disparos { get; set; }
        public int? NPS { get; set; }
        public HistoricoNPS[] Historico { get; set; }
        public NPSOutLier[] Outliers { get; set; }

    }

    public class NPSOutLier
    {
        public ObjetoNomeIndex Campanha { get; set; }
        public int NPS { get; set; }
    }

    public class HistoricoNPS
    {
        public int NPS { get; set; }
        public DateTime DataReferencia { get; set; }
    }

    public class DisparosStats
    {
        public int Disparos { get; set; }
        public int Parciais { get; set; }
        public int Completadas { get; set; }
        public int Pendentes { get; set; }
    }
}

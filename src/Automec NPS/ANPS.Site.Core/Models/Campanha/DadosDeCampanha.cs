using ANPS.Site.Core.Models.Identidades;
using ANPS.Site.Core.Models.Pesquisas;

namespace ANPS.Site.Core.Models.Campanha
{
    public class DadosDeCampanha
    {
        public Campanha Campanha { get; set; }
        public PesquisaViewModel Pesquisa { get; set; }
        public DisparosData Disparos { get; set; }
        public Setorizacao Setorizacao { get; set; }
        public EtapaDeGatilho[] EtapasDeGatilho { get; set; }
        public Gatilho[] Gatilhos { get; set; }
        public ContatoUsuario[] OperadoreDeGatilho { get; set; }
        public GraphData GraphData { get; set; }

    }
}

public class GraphData
{
    public DadosGraficos Dados { get; set; }
    public int? NPS { get; set; }

}

public class DadosGraficos
{
    public int Maximo => (int)(Enviados + Enviados * .1);
    public int Completas { get; set; }
    public int Parciais { get; set; }
    public int Enviados { get; set; }

}

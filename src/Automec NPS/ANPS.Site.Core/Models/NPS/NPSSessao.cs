using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Pesquisas;

namespace ANPS.Site.Core.Models.NPS
{
    public class NPSSessao
    {
        public Campanha Campanha { get; set; }
        public Envio Envio { get; set; }
        public Pesquisa Pesquisa { get; set; }
        public Resposta[] Respostas { get; set; }
        public IndiceNPS IndiceNPS { get; set; }
    }

    public class IndiceNPS
    {
        public bool Calculado { get; set; }
        public double? Valor { get; set; }
    }

    public class Campanha
    {
        public int RegistroID { get; set; }
        public string Nome { get; set; }
    }

    public class Envio
    {
        public object DisparadoEm { get; set; }
        public DateTime? UltimaAbertura { get; set; }
        public DateTime? ConcluidoEm { get; set; }
        public StatusDeEnvio Status { get; set; }
    }

    public class Pesquisa
    {
        public string Nome { get; set; }
        public string TextoRodape { get; set; }
        public string Logo { get; set; }
        public string LogoMime { get; set; }
    }

    public class Resposta
    {
        public string Nome { get; set; }
        public TiposDeEtapas Tipo { get; set; }
        public string Texto { get; set; }
        public int EtapaNumero { get; set; }
        public string StrResposta { get; set; }
    }



}

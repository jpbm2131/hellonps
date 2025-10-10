using ANPS.Lib.Bases;
using Newtonsoft.Json.Linq;

namespace ANPS.Site.Core.Models.Pesquisas
{
    public class PesquisaCompose
    {
        public Pesquisa Pesquisa { get; set; }
        public AuditData Audit { get; set; }
    }

    public class AuditData
    {
        public ObjetoNomeIndex CriadoPor { get; set; }
        public ObjetoNomeIndex Revisor { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataRevisao { get; set; }
    }

    public class Pesquisa : ObjetoNomeIndex
    {
        public required bool Ativa { get; set; }
        public required int ClienteID { get; set; }
        public required string Descricao { get; set; }
        public required string TextoRodape { get; set; }
        public required JArray JsonEtapas { get; set; }
        public DateTime UltimaRevisao { get; set; }
        public DateTime Criacao { get; set; }
        public string LogoBase64 { get; set; }

    }
}

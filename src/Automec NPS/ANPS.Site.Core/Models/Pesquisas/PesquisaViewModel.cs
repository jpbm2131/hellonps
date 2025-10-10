using ANPS.Lib.Bases;

namespace ANPS.Site.Core.Models.Pesquisas
{
    public class PesquisaViewModel : ObjetoNomeIndex
    {
        public string Descricao { get; set; }
        public DateTime Criacao { get; set; }
        public DateTime Revisao { get; set; }

        public bool Ativa { get; set; }
    }
}

using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Campanhas
{
    public class CampanhaReg : ObjetoNomeIndex
    {
        public string Descricao { get; set; }
        public int CriadorID { get; set; }
        public DateTime Criacao { get; set; }
        public DateTime? Validade { get; set; }
        public int DepartamentoID { get; set; }
        public int PesquisaID { get; set; }

        public Campanha ToDTO()
        {
            return new Campanha()
            {
                CriadorID = this.CriadorID,
                DataCriacao = this.Criacao,
                DepartamentoID = this.DepartamentoID,
                Descricao = this.Descricao,
                Nome = this.Nome,
                PesquisaID = this.PesquisaID,
                RegistroID = this.RegistroID,
                Validade = this.Validade,
            };
        }
    }

}

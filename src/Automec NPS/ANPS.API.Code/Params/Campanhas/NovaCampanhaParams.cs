using ANPS.Lib.Rest;
using ANPS.Shared.DTOs.Campanhas;

namespace ANPS.API.Code.Params.Campanhas
{
    public abstract class CampanhaParamsBase
    {
        [Requerido]
        public string Nome { get; set; }
        [Requerido]
        public string Descricao { get; set; }

        public DateTime? Validade { get; set; }

        [RequeridoNonZero]
        public int DepartamentoID { get; set; }


    }

    public class NovaCampanhaParams : CampanhaParamsBase
    {
        public int PesquisaID { get; set; }

        public Campanha ToDTO(int ClienteID, int OperadorID)
        {

            return new Campanha()
            {
                RegistroID = 0,
                Nome = this.Nome,
                CriadorID = OperadorID,
                DataCriacao = DateTime.Now,
                DepartamentoID = this.DepartamentoID,
                PesquisaID = this.PesquisaID,
                Validade = this.Validade,
                Descricao = this.Descricao
            };

        }
    }
}

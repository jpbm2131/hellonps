using ANPS.Lib.Attributes;
using Pnukee.Framework.Net;

namespace ANPS.Shared.DTOs.Campanhas
{
    [SafeModel(true)]
    public class Campanha : IReadOnlyObjetoNomeIndex
    {
        #region Implementation of IReadOnlyObjetoIndexado

        public required int RegistroID { get; init; }

        #endregion

        #region Implementation of IReadOnlyObjetoNomeIndex

        public required string Nome { get; init; }

        #endregion
        public required string Descricao { get; init; }
        public required int PesquisaID { get; init; }
        public required int DepartamentoID { get; init; }

        public required int CriadorID { get; init; }
        public required DateTime DataCriacao { get; init; }
        public required DateTime? Validade { get; init; }

        public CampanhaReg ToReg()
        {

            return new CampanhaReg()
            {
                Criacao = this.DataCriacao,
                CriadorID = this.CriadorID,
                DepartamentoID = this.DepartamentoID,
                Descricao = this.Descricao,
                Nome = this.Nome,
                RegistroID = this.RegistroID,
                Validade = this.Validade,
                PesquisaID = this.PesquisaID
            };

        }
    }
}

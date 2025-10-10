using Pnukee.Framework.Net;

namespace ANPS.Shared.DTOs.NPS
{
    public class Resposta : IReadOnlyObjetoIndexado
    {
        #region Implementation of IReadOnlyObjetoIndexado

        public int RegistroID { get; init; }

        #endregion

        public required int NPSID { get; init; }
        public required int EtapaNum { get; init; }
        public required string Valor { get; init; }

    }
}

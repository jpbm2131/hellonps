using ANPS.Lib.Attributes;

namespace ANPS.Shared.DTOs.Pesquisas
{
    [SafeModel(true)]
    public class EtapaDeGatilho : IEtapaDeGatilho
    {
        #region Implementation of IEtapaDeGatilho

        public required string ID { get; init; }
        public required string Titulo { get; init; }
        public required string TipoString { get; init; }
        public required int EtapaNumero { get; init; }

        #endregion
    }
}

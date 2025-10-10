using ANPS.Shared.DTOs.Pesquisas;

namespace ANPS.Site.Core.Models.Campanha;

public class EtapaDeGatilho : IEtapaDeGatilho
{
    #region Implementation of IEtapaDeGatilho

    public string ID { get; set; }
    public string Titulo { get; set; }
    public string TipoString { get; set; }
    public int EtapaNumero { get; set; }

    #endregion
}
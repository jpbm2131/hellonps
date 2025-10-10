

using ANPS.Lib.Attributes;

namespace ANPS.Shared.DTOs.Campanhas
{
    [SafeModel(true)]
    public abstract record GatilhoMetaData(string Tipo, string EtapaID) : IGatilhoMetaData
    {
    }

    public record ClassificacaoGatilhoMetaData(string Tipo, string EtapaID, byte EstrelasMax) : GatilhoMetaData(Tipo, EtapaID)
    {
    }
    public record PontuacaoGatilhoMetaData(string Tipo, string EtapaID, byte Min, byte Max) : GatilhoMetaData(Tipo, EtapaID)
    {
    }
    public record MultiplaEscolhaGatilhoMetaData(string Tipo, string EtapaID, string[] Opcoes) : GatilhoMetaData(Tipo, EtapaID)
    {
    }
    public record EscolhaUnicaGatilhoMetaData(string Tipo, string EtapaID, string[] Opcoes) : GatilhoMetaData(Tipo, EtapaID)
    {
    }

    public record GatilhoSemMetaData(string Tipo, string EtapaID) : GatilhoMetaData(Tipo, EtapaID)
    {
    }

}

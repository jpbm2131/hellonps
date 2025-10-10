using System.ComponentModel;

namespace ANPS.Shared.DTOs.Pesquisas
{
    public enum TiposDeEtapas
    {
        INDEFINIDO,
        RESPOSTA_CURTA,
        RESPOTA_LONGA,
        [Description("Classificação")]
        CLASSIFICACAO,
        DATA,
        [Description("Escolha Múltipla")]
        ESCOLHA_MULTIPLA,
        [Description("Escolha Única")]
        ESCOLHA_UNICA,
        HORA,
        IMAGEM,
        [Description("Pontuação")]
        PONTUACAO,
        TEXTO

    }
}

using System.ComponentModel;

namespace ANPS.Shared.Sessao;

[Flags]
public enum AutenticacaoFlags : byte
{
    [Description("N/D")]
    ND = 0,
    REQUER_TROCAR_SENHA = 1
}

using ANPS.Lib.Attributes;

namespace ANPS.Shared.DTOs.Campanhas;

[SafeModel(true)]
public class HistoricoNPS
{
    public int NPS { get; set; }
    public DateTime DataReferencia { get; set; }
}
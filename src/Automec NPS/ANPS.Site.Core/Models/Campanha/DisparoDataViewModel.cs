using ANPS.Lib.Bases;
using ANPS.Shared.DTOs.Campanhas;

namespace ANPS.Site.Core.Models.Campanha;

public class DisparoDataViewModel : ObjetoIndexado
{
    public CanaisDeDisparo Canal { get; set; }
    public DateTime Criacao { get; set; }
    public int TotalEnvios { get; set; }
    public int TotalParciais { get; set; }
    public int TotalCompletadas { get; set; }
    public ObjetoNomeIndex Criador { get; set; }
    public StatusDeDisparos Status { get; set; }
}
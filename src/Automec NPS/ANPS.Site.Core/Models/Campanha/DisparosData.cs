namespace ANPS.Site.Core.Models.Campanha;

public class DisparosData
{
    public DisparoDataViewModel[] Disparos { get; set; }
    public int TotalEnvios { get; set; }
    public int TotalParciais { get; set; }
    public int TotalCompletadas { get; set; }

}
namespace ANPS.Lib.Rest;

public class ErrorModel
{
    public ErrorModel()
    {
        this.Titulo = "Erro Ocorrido";
    }
    public string Titulo { get; set; }
    public string Detalhes { get; set; }
    public int ErrorCode { get; set; }
    public int Status { get; set; }
    public string Type { get; set; }
    public string Instance { get; set; }
    public Dictionary<string, object> Extensoes { get; set; } = new();
}

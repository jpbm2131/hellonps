namespace ANPS.Globals.Erros;

public interface IErrorInfo
{
    public int Codigo { get; }
    public string Titulo { get; }
    public int HttpStatus { get; }
    public string Detalhes { get; }
    public Uri ErroInfoEndPoint { get; }
}
namespace ANPS.Sistema.Disparos;

public class ArquivoVazioException : Exception
{
    public ArquivoVazioException() : base("O arquivo de dados está vazio")
    {
    }
}
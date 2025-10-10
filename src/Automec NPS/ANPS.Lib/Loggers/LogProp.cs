#nullable enable
namespace ANPS.Lib.Loggers;

public class LogProp
{
    public LogProp(string Nome, object Valor)
    {
        this.Nome = Nome;
        this.Valor = Valor;
    }

    public string Nome { get; }
    public object Valor { get; }

}

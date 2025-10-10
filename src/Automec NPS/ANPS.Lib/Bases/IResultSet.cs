namespace ANPS.Lib.Bases;

public interface IResultSet
{
    public void Adicionar<T>(string PropNome, T Value);
    public T Obter<T>(string PropertyName);
}
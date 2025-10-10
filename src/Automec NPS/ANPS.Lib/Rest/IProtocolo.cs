namespace ANPS.Lib.Rest;

public interface IProtocolo
{
    public string Proto { get; }
    public int Version { get; }
    public bool Success { get; }
}
public interface IProtocolo<out T> : IProtocolo
{
    public T Payload { get; }
}

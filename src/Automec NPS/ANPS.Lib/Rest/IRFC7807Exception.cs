#nullable enable
namespace ANPS.Lib.Rest
{
    public interface IRFC7807Exception
    {
        public string Titulo { get; }
        public string Detalhes { get; }
        public int Status { get; }
        public string UrlInfoErro { get; }
        public Dictionary<string, object?> Extensoes { get; }
    }

}

using ANPS.Shared.Sessao;

namespace ANPS.Site.Sistema.Sessao
{
    public class Operador
    {
        public int OperadorID { get; init; }
        public string Nome { get; init; }
        public ClassesDeAcesso ClasseAcesso { get; init; }
    }

}

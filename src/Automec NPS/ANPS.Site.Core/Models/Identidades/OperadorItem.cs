using ANPS.Lib.Bases;
using ANPS.Shared.Sessao;

namespace ANPS.Site.Core.Models.Identidades
{
    public class OperadorItem : ObjetoNomeIndex
    {
        public ClassesDeAcesso ClasseDeAcesso { get; set; }
        public bool Bloqueado { get; set; }
    }
}

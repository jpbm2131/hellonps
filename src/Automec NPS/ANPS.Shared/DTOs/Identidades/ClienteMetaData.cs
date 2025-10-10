using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Identidades
{
    public class ClienteMetaData : ObjetoNomeIndex
    {
        public string Alias { get; set; }
        public bool Bloqueado { get; set; }
        public DateTime Cadastro { get; set; }
        public string OmniToken { get; set; }
    }
}

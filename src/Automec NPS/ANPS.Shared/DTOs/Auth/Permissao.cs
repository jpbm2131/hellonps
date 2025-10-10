
using ANPS.Shared.Sessao;
using Newtonsoft.Json;
using Pnukee.Auth.Permissoes;

namespace ANPS.Shared.DTOs.Auth
{
    public class Permissao : IPermissao
    {

        #region Implementation of IPermissao


        public Permissao()
        {

        }

        [JsonConstructor]
        public Permissao(byte PermissaoID, string Nome, string Grupo, string Key, ClassesDeAcesso ClasseDeAcesso, bool Interna, string Descricao)
        {
            this.PermissaoID = PermissaoID;
            this.Nome = Nome;
            this.Grupo = Grupo;
            this.Key = Key;
            this.ClasseDeAcesso = ClasseDeAcesso;
            this.Interna = Interna;
            this.Descricao = Descricao;
        }

        public byte PermissaoID { get; init; }
        public string Nome { get; init; }
        public string Grupo { get; init; }
        public string Key { get; init; }
        public int ObterClasseDeAcesso() => (int)this.ClasseDeAcesso;

        public ClassesDeAcesso ClasseDeAcesso { get; init; }
        public bool Interna { get; init; }
        public string Descricao { get; init; }

        #endregion
    }

}

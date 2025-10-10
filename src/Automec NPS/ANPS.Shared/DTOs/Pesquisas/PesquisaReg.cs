using ANPS.Lib.Bases;
using Newtonsoft.Json.Linq;

namespace ANPS.Shared.DTOs.Pesquisas
{
    public class PesquisaReg : ObjetoNomeIndex
    {
        public int ClienteID { get; set; }
        public DateTime Criacao { get; set; }
        public DateTime UltimaRevisao { get; set; }
        public int RevisaoOperadorID { get; set; }
        public int CriacaoOperadorID { get; set; }
        public bool Arquivada { get; set; }
        public string Descricao { get; set; }
        public string JsonEtapas { get; set; }
        public string TextoRodape { get; set; }
        public byte[] Logo { get; set; }
        public string LogoMime { get; set; }

        public Pesquisa ToDTO()
        {
            return new Pesquisa()
            {

                Ativa = !this.Arquivada,
                ClienteID = this.ClienteID,
                Criacao = this.Criacao,
                Descricao = this.Descricao,
                JsonEtapas = JArray.Parse(this.JsonEtapas),
                LogoBin = this.Logo,
                LogoMime = this.LogoMime,
                Nome = this.Nome,
                RegistroID = this.RegistroID,
                TextoRodape = this.TextoRodape,
                UltimaRevisao = this.UltimaRevisao
            };
        }
    }
}

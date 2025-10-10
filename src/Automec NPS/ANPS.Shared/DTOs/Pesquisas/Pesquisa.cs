using ANPS.Lib.Attributes;
using ANPS.Lib.Bases;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Shared.DTOs.Pesquisas
{
    [SafeModel(true)]
    public class Pesquisa : ObjetoNomeIndex
    {
        public required bool Ativa { get; init; }
        public required int ClienteID { get; init; }
        public required string Descricao { get; init; }
        public required string TextoRodape { get; init; }
        [ModelIgnore()]
        public required byte[] LogoBin { get; init; }
        public required JArray JsonEtapas { get; init; }
        public DateTime UltimaRevisao { get; init; }
        public DateTime Criacao { get; init; }
        [ModelIgnore()]
        public string LogoMime { get; set; }
        public string LogoBase64
        {
            get
            {
                if (this.LogoMime.IsNullOrEmpty()) return null;
                if (!this.LogoBin.SafeAny()) return null;

                return $"data:{this.LogoMime};base64,{Convert.ToBase64String(this.LogoBin)}";
            }
        }

        public PesquisaReg ToReg(int RevisaoOperadorID)
        {
            return new PesquisaReg
            {
                Arquivada = !this.Ativa,
                ClienteID = this.ClienteID,
                Criacao = this.Criacao.DateOuNow(),
                Descricao = this.Descricao,
                Nome = this.Nome,
                RegistroID = this.RegistroID,
                UltimaRevisao = this.UltimaRevisao.DateOuNow(),
                RevisaoOperadorID = RevisaoOperadorID,
                CriacaoOperadorID = RevisaoOperadorID,
                JsonEtapas = this.JsonEtapas.ToString(),
                Logo = this.LogoBin,
                TextoRodape = this.TextoRodape,
                LogoMime = this.LogoMime
            };
        }


    }
}

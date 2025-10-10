using ANPS.Lib.Rest;
using ANPS.Shared.DTOs.Pesquisas;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.API.Code.Params.Pesquisas
{
    public abstract class PesquisaParamsBase
    {
        [Requerido]
        public string Nome { get; set; }

        [Requerido]
        public string Descricao { get; set; }

        public bool Ativa { get; set; }
        public string LogoBase64 { get; set; }
        public string LogoMime { get; set; }

        public string TextoRodape { get; set; }

        [Requerido]
        public JArray JsonEtapas { get; set; }
        protected Pesquisa InternalToDTO(int ClienteID)
        {
            return new Pesquisa()
            {
                Ativa = this.Ativa,
                ClienteID = ClienteID,
                Nome = this.Nome,
                Descricao = this.Descricao,
                TextoRodape = this.TextoRodape,
                LogoBin = !this.LogoBase64.IsNullOrEmpty() ? Convert.FromBase64String(this.LogoBase64) : null,
                LogoMime = this.LogoMime,
                JsonEtapas = this.JsonEtapas,
                Criacao = DateTime.Now,
                UltimaRevisao = DateTime.Now
            };

        }

    }

    public class NovaPesquisaParams : PesquisaParamsBase
    {
        public Pesquisa ToDTO(int ClienteID)
        {
            return base.InternalToDTO(ClienteID);
        }
    }

    public class PesquisaParams : PesquisaParamsBase
    {
        public Pesquisa ToDTO(int PesquisaID, int ClienteID)
        {
            var Ret = base.InternalToDTO(ClienteID);
            Ret.RegistroID = PesquisaID;

            return Ret;

        }
    }

}

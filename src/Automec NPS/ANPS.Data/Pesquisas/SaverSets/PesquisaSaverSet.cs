using ANPS.Shared.DTOs.Pesquisas;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Pesquisas
{
    internal class PesquisaSaverSet : SaverSet<PesquisaReg>
    {
        public PesquisaSaverSet(PesquisaReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<PesquisaReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("pesquisas", "pesquisaid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("nome", o.Nome, BDDataTypes.STRING, 50);
            SP.Campos.Adicionar("ultimarevisao", DateTime.Now, BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("revisao_operadorid", o.RevisaoOperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("arquivada", o.Arquivada, BDDataTypes.BOOLEAN);
            SP.Campos.Adicionar("descricao", o.Descricao, BDDataTypes.STRING, 1024);
            SP.Campos.Adicionar("etapas", o.JsonEtapas, BDDataTypes.STRING);
            SP.Campos.Adicionar("texto_rodape", o.TextoRodape, BDDataTypes.STRING);
            SP.Campos.Adicionar("logo", o.Logo, BDDataTypes.BINARY);
            SP.Campos.Adicionar("logo_mime", o.LogoMime, BDDataTypes.STRING);

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("criacao_operadorid", o.CriacaoOperadorID, BDDataTypes.INT);
                SP.Campos.Adicionar("criacao", o.Criacao.DateOuNow(), BDDataTypes.DATAHORA);
            }
            return SP;


        }

        #endregion
    }
}

using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Campanhas.SaverSets
{
    internal class CampanhaSaverSet : SaverSet<CampanhaReg>
    {
        public CampanhaSaverSet(CampanhaReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<CampanhaReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("campanhas", "campanhaid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("departamentoid", o.DepartamentoID, BDDataTypes.INT);
            SP.Campos.Adicionar("nome", o.Nome, BDDataTypes.STRING, 100);
            SP.Campos.Adicionar("descricao", o.Descricao, BDDataTypes.STRING, 250);
            SP.Campos.Adicionar("validade", o.Validade, BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("pesquisaid", o.PesquisaID, BDDataTypes.INT);

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("criacao", o.Criacao.DateOuNow(), BDDataTypes.DATAHORA);
                SP.Campos.Adicionar("criadorid", o.CriadorID, BDDataTypes.INT);
            }

            return SP;


        }

        #endregion
    }
}

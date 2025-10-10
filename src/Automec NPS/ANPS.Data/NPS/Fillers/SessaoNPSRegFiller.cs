using ANPS.Shared.DTOs.NPS;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.NPS.Fillers
{
    internal class SessaoNPSRegFiller : DataFiller<SessaoNPSReg>
    {
        public SessaoNPSRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public SessaoNPSRegFiller(DataPackSource DataPackSource, SessaoNPSReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<SessaoNPSReg>

        protected override void Popular(SessaoNPSReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("sessaoid");
            O.EnvioID = Dados.ObterDataInt("envioid");
            O.PesquisaID = Dados.ObterDataInt("pesquisaid");
            O.CampanhaID = Dados.ObterDataInt("campanhaid");
            O.DisparoID = Dados.ObterDataInt("disparoid");
            O.JsonRespostas = Dados.ObterDataString("respostas");
            O.Finalizada = Dados.ObterDataBol("finalizada");
            O.IndiceNPS = Dados.EhCampoNulo("nota_nps") ? null : (double?)Dados.ObterDataDec("nota_nps");
        }

        #endregion
    }
}

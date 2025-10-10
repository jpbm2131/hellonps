using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Campanhas.Fillers
{
    public class DisparoRegFiller : DataFiller<DisparoReg>
    {
        public DisparoRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public DisparoRegFiller(DataPackSource DataPackSource, DisparoReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<DisparoReg>

        protected override void Popular(DisparoReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("disparoid");
            O.OperadorID = Dados.ObterDataInt("operadorid");
            O.Canal = Dados.ObterEnum<CanaisDeDisparo>("canal");
            O.QuantDisparos = Dados.ObterDataInt("quantdisparos");
            O.QuantParciais = Dados.ObterDataInt("quantparciais");
            O.QuantCompletadas = Dados.ObterDataInt("quantcompletadas");
            O.Agendamento = Dados.ObterDataDate("agendamento");
            O.Status = Dados.ObterEnum<StatusDeDisparos>("status");
            O.Criacao = Dados.ObterDataDate("criacao");
            O.CampanhaID = Dados.ObterDataInt("campanhaid");
            O.MetaDataCanal = Dados.ObterDataString("metadata_canal");


        }

        #endregion
    }
}

using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Campanhas.SaverSets
{
    internal class DisparoSaverSet : SaverSet<DisparoReg>
    {
        public DisparoSaverSet(DisparoReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<DisparoReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {
            var SP = CriarSaverPackInfo("campanhas_disparos", "disparoid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("campanhaid", o.CampanhaID, BDDataTypes.INT);
            SP.Campos.Adicionar("canal", o.Canal.ToString(), BDDataTypes.STRING);
            SP.Campos.Adicionar("quantdisparos", o.QuantDisparos.ToString(), BDDataTypes.INT);
            SP.Campos.Adicionar("agendamento", o.Agendamento.ToISO(), BDDataTypes.DATAHORA);
            SP.Campos.Adicionar("status", o.Status.ToString(), BDDataTypes.STRING);
            SP.Campos.Adicionar("metadata_canal", o.MetaDataCanal, BDDataTypes.STRING);

            if (SP.NovoRegistro)
            {
                SP.Campos.Adicionar("criacao", o.Criacao.DateOuNow(), BDDataTypes.DATAHORA);
                SP.Campos.Adicionar("operadorid", o.OperadorID, BDDataTypes.INT);
            }

            return SP;
        }

        #endregion
    }
}

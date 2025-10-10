using ANPS.Shared.DTOs.Campanhas;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Campanhas.SaverSets
{
    internal class EnvioSaverSet : SaverSet<EnvioReg>
    {
        public EnvioSaverSet(EnvioReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<EnvioReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {

            var SP = CriarSaverPackInfo("campanhas_disparos_envios", "envioid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("disparoid", o.DisparoID, BDDataTypes.INT);
            SP.Campos.Adicionar("destino", o.Destino, BDDataTypes.STRING, 13);
            SP.Campos.Adicionar("status", o.Status.ToString(), BDDataTypes.STRING);
            SP.Campos.Adicionar("status", o.Status.ToString(), BDDataTypes.STRING);
            SP.Campos.Adicionar("variaveis", o.Variaveis, BDDataTypes.STRING);
            SP.Campos.Adicionar("sendproto", o.SendProto, BDDataTypes.STRING);

            if (o.DisparadoEm.HasValue)
                SP.Campos.Adicionar("disparado_em", o.DisparadoEm.Value, BDDataTypes.DATAHORA);

            if (o.UltimaAbertura.HasValue)
                SP.Campos.Adicionar("ultima_abertura", o.UltimaAbertura.Value, BDDataTypes.DATAHORA);

            if (o.ConcluidoEm.HasValue)
                SP.Campos.Adicionar("concluido_em", o.ConcluidoEm.Value, BDDataTypes.DATAHORA);

            if (o.ConcluidoEm.HasValue)
                SP.Campos.Adicionar("concluido_em", o.ConcluidoEm.Value, BDDataTypes.DATAHORA);

            return SP;


        }

        #endregion
    }
}

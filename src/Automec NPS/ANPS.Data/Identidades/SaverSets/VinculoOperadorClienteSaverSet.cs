using ANPS.Shared.DTOs.Auth;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Identidades.SaverSets
{
    internal class VinculoOperadorClienteSaverSet : SaverSet<VinculoDeOperadorReg>
    {
        public VinculoOperadorClienteSaverSet(VinculoDeOperadorReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        #region Overrides of SaverSet<VinculoDeOperadorReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {


            var SP = CriarSaverPackInfo("operadores_clientes_map", "registroid");

            var o = this.OrigemDeDados;

            SP.Campos.Adicionar("operadorid", o.OperadorID, BDDataTypes.INT);
            SP.Campos.Adicionar("clienteid", o.ClienteID, BDDataTypes.INT);
            SP.Campos.Adicionar("bloqueado", o.Bloqueado, BDDataTypes.BOOLEAN);
            SP.Campos.Adicionar("classeacesso", o.ClassesDeAcesso, BDDataTypes.STRING);
            SP.Campos.Adicionar("permissoes", ToArray(o.Permissoes), BDDataTypes.STRING);
            SP.Campos.Adicionar("proibicoes", ToArray(o.Proibicoes), BDDataTypes.STRING);


            return SP;


        }

        private string ToArray(byte[] ByteArray)
        {
            if (ByteArray is null) return null;
            return $"{{{string.Join(',', ByteArray.Select(X => X.ToString()))}}}";
        }

        #endregion
    }
}

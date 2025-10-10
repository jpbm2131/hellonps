using Pnukee.Framework.Net;

namespace ANPS.Lib.Bases
{
    public abstract class ObjetoIndexado : IObjetoIndexado
    {
        #region Implementation of IReadOnlyObjetoIndexado

        public int RegistroID { get; set; }

        #endregion
        int IReadOnlyObjetoIndexado.RegistroID => RegistroID;

        public override string ToString() => $"[ID: {this.RegistroID}]";

    }
}

using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data
{
    internal class ObjetoNomeIndexFiller : DataFiller<IReadOnlyObjetoNomeIndex>
    {
        private readonly string _CampoRegistroID;
        private readonly string _CampoNome;

        public ObjetoNomeIndexFiller(DataPackSource DataPackSource, string CampoRegistroID, string CampoNome) : base(DataPackSource)
        {
            _CampoRegistroID = CampoRegistroID;
            _CampoNome = CampoNome;
        }

        #region Overrides of DataFiller<IReadOnlyObjetoNomeIndex>

        protected override void Popular(IReadOnlyObjetoNomeIndex O, DataPack Dados)
        {

        }

        #endregion

        public override IReadOnlyObjetoNomeIndex CriarObjeto(DataPack Dados)
        {
            return new ObjetoNI(Dados.ObterDataInt(_CampoRegistroID), Dados.ObterDataString(_CampoNome));
        }


    }

    public class ObjetoNI : IReadOnlyObjetoNomeIndex
    {


        #region Implementation of IReadOnlyObjetoIndexado

        internal ObjetoNI(int RegistroID, string Nome)
        {
            this.RegistroID = RegistroID;
            this.Nome = Nome;
        }

        public int RegistroID { get; }

        #endregion

        #region Implementation of IReadOnlyObjetoNomeIndex

        public string Nome { get; }

        #endregion
    }

}

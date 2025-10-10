namespace ANPS.Data.Campanhas.Filtros
{
    public class FiltrosDeDisparos
    {
        private FiltrosDeDisparos()
        {

        }

        public int CampanhaID { get; init; }
        public int DisparoID { get; init; }

        public bool Parciais { get; set; }
        public bool Finalizados { get; set; }
        public List<string> Status = [];

        public static FiltrosDeDisparos ObterDoDisparo(int DisparoID)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(DisparoID);

            return new FiltrosDeDisparos()
            {
                DisparoID = DisparoID
            };

        }

        public static FiltrosDeDisparos ObterDaCampanha(int CampanhaID)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(CampanhaID);

            return new FiltrosDeDisparos()
            {
                CampanhaID = CampanhaID
            };
        }

    }
}

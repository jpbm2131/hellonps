using ANPS.Lib.Attributes;

namespace ANPS.Shared.DTOs.Campanhas
{
    [SafeModel(true)]
    public class InfoDisparos
    {
        public int Disparos { get; set; }
        public int Parciais { get; set; }

        public int Completadas { get; set; }
        public int Pendentes => Disparos - (Parciais + Completadas);
    }
}

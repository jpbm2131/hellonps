using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Estrutural
{
    public class OperadorDepartamentoMapReg : ObjetoIndexado
    {
        public int DepartamentoID { get; set; }
        public int OperadorID { get; set; }
        public bool EhGestor { get; set; }
    }
}

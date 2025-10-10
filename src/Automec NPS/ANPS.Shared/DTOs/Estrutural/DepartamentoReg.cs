using ANPS.Lib.Bases;

namespace ANPS.Shared.DTOs.Estrutural;

public class DepartamentoReg : ObjetoNomeIndex
{
    public int EstabelecimentoID { get; set; }
    public bool Ativo { get; set; }

}
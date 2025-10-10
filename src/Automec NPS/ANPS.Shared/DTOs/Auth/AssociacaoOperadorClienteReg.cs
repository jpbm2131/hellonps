using ANPS.Shared.Sessao;
using Pnukee.Framework.Net;

namespace ANPS.Shared.DTOs.Auth;

public class AssociacaoOperadorClienteReg : IObjetoIndexado
{
    #region Implementation of IObjetoIndexado

    public int RegistroID { get; set; }

    #endregion
    public int OperadorID { get; set; }
    public int ClienteID { get; set; }
    public bool AssociacaoBloqueada { get; set; }
    public bool ClienteBloqueado { get; set; }

    public ClassesDeAcesso ClassesDeAcesso { get; set; }

    public byte[] Permissoes { get; set; }
    public byte[] Proibicoes { get; set; }
    public string ClienteNome { get; set; }
    public string OperadorNome { get; set; }

}
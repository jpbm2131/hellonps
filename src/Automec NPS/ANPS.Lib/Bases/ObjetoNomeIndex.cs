using ANPS.Lib.Attributes;
using Pnukee.Framework.Net;

namespace ANPS.Lib.Bases;

[SafeModel(true)]
public class ObjetoNomeIndex : IObjetoNomeIndex
{
    public ObjetoNomeIndex()
    {

    }

    public ObjetoNomeIndex(int RegistroID, string Nome)
    {
        this.RegistroID = RegistroID;
        this.Nome = Nome;
    }
    #region Implementation of IReadOnlyObjetoIndexado

    public string Nome { get; set; }

    int IObjetoNomeIndex.RegistroID
    {
        get => RegistroID;
        set => RegistroID = value;
    }

    int IReadOnlyObjetoIndexado.RegistroID => RegistroID;

    #endregion

    #region Implementation of IReadOnlyObjetoNomeIndex

    string IReadOnlyObjetoNomeIndex.Nome => Nome;

    #endregion

    #region Implementation of IObjetoIndexado

    public int RegistroID { get; set; }

    #endregion

    public override string ToString()
    {
        return $"[{this.RegistroID}-{this.Nome.Ou("[Null]")}]";
    }
}
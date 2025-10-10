using System.Reflection;

namespace ANPS.Lib.Models;

public interface IModelDirector
{
    DiretivaDeModelagem AnalisarPropriedade(object Entidade, PropertyInfo Propriedade, object ValorOriginal, in DiretivaDeModelagem DiretivaOriginal);
}
using System.Reflection;

namespace ANPS.Lib.Models
{
    public class ObjectModelDirector : IModelDirector
    {
        #region Implementation of IModelDirector

        public DiretivaDeModelagem AnalisarPropriedade(object Entidade, PropertyInfo Propriedade, object ValorOriginal, in DiretivaDeModelagem DiretivaOriginal)
        {

            if (Entidade.GetType() == typeof(object))
            {
                DiretivaOriginal.Incluir = true;
            }

            return DiretivaOriginal;
        }

        #endregion
    }
}

using System.Reflection;
using Newtonsoft.Json.Linq;

namespace ANPS.Lib.Models
{
    public class PesquisaModelDirector : IModelDirector
    {
        #region Implementation of IModelDirector

        public DiretivaDeModelagem AnalisarPropriedade(object Entidade, PropertyInfo Propriedade, object ValorOriginal, in DiretivaDeModelagem DiretivaOriginal)
        {
            if (!Propriedade.Name.Equals("jsonEtapas", StringComparison.OrdinalIgnoreCase)) return DiretivaOriginal;

            DiretivaOriginal.ValorTransformado = ExtrairJArray((JArray)ValorOriginal);
            DiretivaOriginal.Incluir = true;
            return DiretivaOriginal;

        }

        public static List<Dictionary<string, object>> ExtrairJArray(JArray JArray)
        {
            if (JArray == null) return new List<Dictionary<string, object>>();

            var Result = new List<Dictionary<string, object>>();

            foreach (var JToken in JArray)
            {
                var JObject = (JObject)JToken;
                var Dictionary = JObject.ToObject<Dictionary<string, object>>();
                Result.Add(Dictionary);
            }

            return Result;
        }
        #endregion
    }
}

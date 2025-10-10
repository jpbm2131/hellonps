using System.Collections;
using System.Reflection;
using ANPS.Lib.Attributes;
using ANPS.Lib.Bases;
using Pnukee.Framework.Net;

namespace ANPS.Lib.Models
{
    public class ModelFactory
    {
        private readonly IModelDirector _Director;
        private readonly Dictionary<string, object> _ModelDic = new();
        private object _Root = null;

        public ModelFactory()
        {

        }
        public ModelFactory(IModelDirector Director)
        {
            _Director = Director;
        }

        public void SetRoot(object Root)
        {
            _Root = Root;
        }

        public void AdicionarDTO(string Nome, object DTO)
        {
            _ModelDic[Nome] = DTO;
        }

        public void AdicionarProp(string Chave, object Valor)
        {
            _ModelDic[Chave] = Valor;
        }

        public IObjetoDinamico ObterModelMap(bool SuprimirPropriedadeRoot)
        {
            return ObterModelMap(" ");
        }
        public IObjetoDinamico ObterModelMap(string ArrayRootKey = "dados")
        {
            if (ArrayRootKey.IsNullOrEmpty(false)) ArrayRootKey = "dados";
            ArrayRootKey = ArrayRootKey.Trim();

            var Resultado = new ObjetoDinamico();

            if (_Root != null)
            {
                if (_Root is IResultSet)
                {
                    var ResultSetType = _Root.GetType();
                    var CampoInterno = ResultSetType.GetField("_Properties", BindingFlags.NonPublic | BindingFlags.Instance);

                    if (CampoInterno?.GetValue(_Root) is Dictionary<string, object> Props)
                    {
                        foreach (var Kvp in Props)
                        {
                            if (!Resultado.ContainsKey(ToCamelCase(Kvp.Key))) Resultado[ToCamelCase(Kvp.Key)] = ProcessarObjeto(Kvp.Value);
                        }
                    }
                } else if (_Root is IEnumerable<IResultSet> LResultSet)
                {
                    var Ret = new List<IObjetoDinamico>();

                    foreach (IResultSet Set in LResultSet)
                    {
                        var ResultSetType = Set.GetType();
                        var CampoInterno = ResultSetType.GetField("_Properties", BindingFlags.NonPublic | BindingFlags.Instance);
                        var DinRet = new ObjetoDinamico();

                        if (CampoInterno?.GetValue(Set) is Dictionary<string, object> Props)
                        {
                            foreach (var Kvp in Props)
                            {

                                if (!DinRet.ContainsKey(ToCamelCase(Kvp.Key))) DinRet[ToCamelCase(Kvp.Key)] = ProcessarObjeto(Kvp.Value);

                            }
                        }

                        Ret.Add(DinRet);

                    }

                    Resultado[ArrayRootKey] = Ret.ToArray();
                } else
                {
                    var RootObj = ProcessarObjeto(_Root);

                    if (RootObj is ObjetoDinamico ObjDyn)
                    {
                        foreach (var Kvp in ObjDyn)
                        {
                            if (!Resultado.ContainsKey(ToCamelCase(Kvp.Key))) Resultado[ToCamelCase(Kvp.Key)] = Kvp.Value;
                        }
                    } else
                    {
                        return new ObjetoDinamico { { ArrayRootKey, RootObj } };
                    }
                }
            }


            foreach (var Kvp in _ModelDic) Resultado[ToCamelCase(Kvp.Key)] = ProcessarObjeto(Kvp.Value);

            return Resultado;
        }

        private object ProcessarObjeto(object Obj)
        {
            if (Obj is null || Obj is string || Obj.GetType().IsPrimitive) return Obj;

            if (Obj is IEnumerable Enumerable and not IDictionary)
            {
                var List = new List<object>();
                foreach (var Item in Enumerable) List.Add(ProcessarObjeto(Item));
                return List;
            }

            var Tipo = Obj.GetType();

            if (Tipo.IsAssignableTo(typeof(IDictionary)))
            {
                return Obj;
            }

            if (Tipo.IsClass && Tipo != typeof(string))
            {
                var SafeAttr = Tipo.GetCustomAttribute<SafeModelAttribute>();
                var PermitirTodos = SafeAttr?.PermitirTodos == true;

                PermitirTodos = PermitirTodos || EhAnonymousType(Tipo);

                var Props = Tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var Dict = new ObjetoDinamico();

                foreach (var Prop in Props)
                {
                    var EhIgnorado = (Prop.GetCustomAttribute<ModelIgnoreAttribute>() != null);
                    var EhPermitido = PermitirTodos || Prop.GetCustomAttribute<ModelPropAttribute>() != null;

                    var DeveIncluir = EhPermitido && !EhIgnorado;

                    var NomeFinal = ToCamelCase(Prop.Name);
                    var RenameAttr = Prop.GetCustomAttribute<ModelPropNomeAttribute>();

                    if (RenameAttr != null) NomeFinal = ToCamelCase(RenameAttr.NomeProp);

                    var Valor = Prop.GetValue(Obj);

                    if (Prop.PropertyType.IsEnum && Prop.GetCustomAttribute<ModelRawEnumAttribute>() is null)
                    {
                        var TipoEnum = Prop.PropertyType;
                        var EnumInfoTipo = typeof(EnumInfo<>).MakeGenericType(TipoEnum);
                        Valor = Activator.CreateInstance(EnumInfoTipo, Valor);
                    }

                    var DiretivaBase = new DiretivaDeModelagem(DeveIncluir, NomeFinal, Valor);

                    // Se houver um diretor, ele pode modificar a diretiva
                    var DiretivaFinal = _Director?.AnalisarPropriedade(Obj, Prop, Valor, in DiretivaBase) ?? DiretivaBase;

                    if (!DiretivaFinal.Incluir) continue;

                    Dict[DiretivaFinal.NomeFinal] = ProcessarObjeto(DiretivaFinal.ValorTransformado);
                }

                return Dict;
            }

            return Obj;
        }

        private string ToCamelCase(string PropNome)
        {
            if (string.IsNullOrEmpty(PropNome) || !char.IsUpper(PropNome[0]))
                return PropNome;

            return char.ToLower(PropNome[0]) + PropNome[1..];
        }

        private bool EhAnonymousType(Type Type)
        {
            return Attribute.IsDefined(Type, typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false) &&
                   Type.Name.Contains("AnonymousType", StringComparison.Ordinal);
        }
    }

    public class ObjetoDinamico : Dictionary<string, object>, IObjetoDinamico
    {

    }

    public interface IObjetoDinamico
    {
    }
}


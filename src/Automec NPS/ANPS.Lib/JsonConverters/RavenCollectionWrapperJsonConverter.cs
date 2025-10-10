using System.Collections;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ANPS.Lib.JsonConverters
{
    public sealed class RavenCollectionWrapperJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type T)
        {
            if (T == typeof(string)) return false;
            if (typeof(IDictionary).IsAssignableFrom(T)) return true;
            if (typeof(IEnumerable).IsAssignableFrom(T)) return true;
            return false;
        }

        public override void WriteJson(JsonWriter Writer, object Value, JsonSerializer Serializer)
        {
            Writer.WriteStartObject();
            Writer.WritePropertyName("Colecao");

            if (Value is IDictionary Dict)
            {
                Writer.WriteStartObject();
                foreach (var Key in Dict.Keys)
                {
                    Writer.WritePropertyName(Key?.ToString() ?? "");
                    Serializer.Serialize(Writer, Dict[Key]); // item, não o dicionário
                }
                Writer.WriteEndObject();
            } else if (Value is IEnumerable En)
            {
                Writer.WriteStartArray();
                foreach (var Item in En)
                    Serializer.Serialize(Writer, Item);     // item, não a coleção
                Writer.WriteEndArray();
            } else
            {
                Serializer.Serialize(Writer, Value);         // fallback
            }

            Writer.WriteEndObject();
        }

        public override object ReadJson(JsonReader R, Type T, object ExistingValue, JsonSerializer S)
        {
            if (R.TokenType == JsonToken.Null) return null;
            var Jo = JObject.Load(R);
            var Token = Jo["Colecao"] ?? throw new JsonSerializationException("Campo 'Colecao' não encontrado.");

            // Dicionários
            if (typeof(IDictionary).IsAssignableFrom(T))
            {
                if (!T.IsInterface && !T.IsAbstract)
                {
                    var Dict = (IDictionary)(ExistingValue ?? Activator.CreateInstance(T));
                    using var Tr = Token.CreateReader();
                    S.Populate(Tr, Dict);
                    return Dict;
                }
                // IDictionary<TKey,TValue> → Dictionary<TKey,TValue>
                if (T.IsGenericType)
                {
                    var Args = T.GetGenericArguments();
                    var Concrete = typeof(Dictionary<,>).MakeGenericType(Args);
                    return Token.ToObject(Concrete, S);
                }
                // IDictionary sem genéricos
                return Token.ToObject<Dictionary<string, object>>(S);
            }

            // Arrays
            if (T.IsArray)
            {
                var Elem = T.GetElementType();
                var ArrType = Elem.MakeArrayType();
                return Token.ToObject(ArrType, S);
            }

            // Coleções genéricas (IEnumerable<T>/IList<T>/ICollection<T>/ISet<T>)
            if (T.IsInterface || T.IsAbstract)
            {
                var IenumT = T.IsGenericType ? T.GetInterfaces().Concat(new[] { T })
                                                   .FirstOrDefault(X => X.IsGenericType && X.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                                             : null;
                if (IenumT != null)
                {
                    var Elem = IenumT.GetGenericArguments()[0];
                    // IList/ ICollection → List<T>
                    var ListType = typeof(List<>).MakeGenericType(Elem);
                    return Token.ToObject(ListType, S);
                }
            } else if (typeof(IEnumerable).IsAssignableFrom(T))
            {
                // Tipo concreto de coleção com ctor padrão
                var Coll = ExistingValue ?? Activator.CreateInstance(T);
                using var Tr = Token.CreateReader();
                S.Populate(Tr, Coll);
                return Coll;
            }

            // Fallback
            return Token.ToObject(T, S);
        }
    }
}

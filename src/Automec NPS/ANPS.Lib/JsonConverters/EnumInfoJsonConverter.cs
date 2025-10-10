using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ANPS.Lib.JsonConverters
{
    public class EnumInfoJsonConverter<T> : JsonConverter<T> where T : Enum
    {
        #region Overrides of JsonConverter<T>

        public override void WriteJson(JsonWriter Writer, T Value, JsonSerializer Serializer)
        {
            throw new NotSupportedException();
        }

        public override T ReadJson(JsonReader Reader, Type ObjectType, T ExistingValue, bool HasExistingValue, JsonSerializer Serializer)
        {
            JObject Obj = JObject.Load(Reader);

            object EnumID = Obj.Value<int>("valor");
            Type TipoBase = Enum.GetUnderlyingType(typeof(T));

            if (TipoBase == typeof(short))
            {
                if ((int)EnumID > short.MaxValue) throw new ArgumentOutOfRangeException($"O valor não pode ser maior que {short.MaxValue} para este enum");
                EnumID = Convert.ToInt16(EnumID);

            } else if (TipoBase == typeof(byte))
            {
                if ((int)EnumID < 0) throw new InvalidOperationException("O valor não pode ser menor que zero para este enum");
                if ((int)EnumID > byte.MaxValue) throw new InvalidOperationException($"O valor não pode ser maior que {byte.MaxValue} para este enum");
                EnumID = Convert.ToByte(EnumID);
            }



            if (!Enum.IsDefined(typeof(T), EnumID))
            {
                throw new IndexOutOfRangeException($"O valor '{EnumID}' não faz parte do enum '{typeof(T).FullName}'");
            }

            return (T)Enum.Parse(typeof(T), EnumID.ToString());
        }

        public override bool CanWrite => false;
        #endregion
    }
}

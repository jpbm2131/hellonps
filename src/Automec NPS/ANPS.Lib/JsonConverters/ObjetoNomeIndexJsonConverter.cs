using ANPS.Lib.Bases;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;

namespace ANPS.Lib.JsonConverters
{
    public class ObjetoNomeIndexJsonConverter : JsonConverter<IObjetoNomeIndex>
    {
        #region Overrides of JsonConverter<IObjetoNomeIndex>

        public override void WriteJson(JsonWriter Writer, IObjetoNomeIndex Value, JsonSerializer Serializer)
        {
            var J = JToken.FromObject(Value);
            J.WriteTo(Writer);
        }

        public override IObjetoNomeIndex ReadJson(JsonReader Reader, Type ObjectType, IObjetoNomeIndex ExistingValue, bool HasExistingValue, JsonSerializer Serializer)
        {
            var J = JObject.Load(Reader);
            if (J.Type == JTokenType.Null) return null;


            var RegistroID = J.GetValue("RegistroID", StringComparison.OrdinalIgnoreCase).Value<int>();
            var Nome = J.GetValue("Nome", StringComparison.OrdinalIgnoreCase).Value<string>();


            return new ObjetoNomeIndex(RegistroID, Nome);

        }

        #endregion
    }

    public class ReadOnlyObjetoNomeIndexJsonConverter : JsonConverter<IReadOnlyObjetoNomeIndex>
    {
        #region Overrides of JsonConverter<IObjetoNomeIndex>

        public override void WriteJson(JsonWriter Writer, IReadOnlyObjetoNomeIndex Value, JsonSerializer Serializer)
        {
            var J = JToken.FromObject(Value);
            J.WriteTo(Writer);
        }

        public override IReadOnlyObjetoNomeIndex ReadJson(JsonReader Reader, Type ObjectType, IReadOnlyObjetoNomeIndex ExistingValue, bool HasExistingValue, JsonSerializer Serializer)
        {
            var J = JObject.Load(Reader);
            if (J.Type == JTokenType.Null) return null;


            var RegistroID = J.GetValue("RegistroID", StringComparison.OrdinalIgnoreCase).Value<int>();
            var Nome = J.GetValue("Nome", StringComparison.OrdinalIgnoreCase).Value<string>();


            return new ObjetoNomeIndex(RegistroID, Nome);

        }

        #endregion
    }
}

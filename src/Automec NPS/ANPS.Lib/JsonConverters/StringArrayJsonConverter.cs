using Newtonsoft.Json;

namespace ANPS.Lib.JsonConverters
{
    public class StringArrayJsonConverter : JsonConverter<string[]>
    {
        public override void WriteJson(JsonWriter Writer, string[] Value, JsonSerializer Serializer)
        {
            Writer.WriteValue(string.Join(",", new string[1]
            {
                Value.ToString()
            }));
        }

        public override string[] ReadJson(JsonReader Reader, Type ObjectType, string[] ExistingValue, bool HasExistingValue, JsonSerializer Serializer)
        {
            return ((string)Reader.Value).Split(',');
        }
    }

}

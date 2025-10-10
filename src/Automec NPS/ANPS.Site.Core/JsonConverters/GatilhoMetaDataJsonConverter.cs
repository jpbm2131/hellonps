using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.Factoryes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ANPS.Site.Core.JsonConverters
{
    public class GatilhoMetaDataJsonConverter : JsonConverter<IGatilhoMetaData>
    {
        #region Overrides of JsonConverter<IGatilhoMetaData>

        public override void WriteJson(JsonWriter Writer, IGatilhoMetaData Value, JsonSerializer Serializer)
        {
            throw new NotSupportedException();
        }

        public override IGatilhoMetaData ReadJson(JsonReader Reader, Type ObjectType, IGatilhoMetaData ExistingValue, bool HasExistingValue, JsonSerializer Serializer)
        {

            return GatilhosMetaDataFactory.ConverterDoJsonDeRegistro(JObject.Load(Reader));
        }

        #endregion

        public override bool CanWrite => false;

    }
}

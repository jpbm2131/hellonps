using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Pnukee.Framework.Net;

namespace ANPS.Lib.Rest
{
    internal class ResponseContractResolver : CamelCasePropertyNamesContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo Member, MemberSerialization MemberSerialization)
        {

            // Cria a propriedade como um padrão
            var Property = base.CreateProperty(Member, MemberSerialization);

            // Verifica se o atributo é um Mapeamento de propriedade
            if (Property.AttributeProvider.GetAttributes(typeof(JsonIgnoreCondicional), true).Any())
            {
                var Attr = (JsonIgnoreCondicional)Property.AttributeProvider.GetAttributes(typeof(JsonIgnoreCondicional), true).First();
                if (!Attr.PropCondicional.IsNullOrEmpty())
                {

                    Property.ValueProvider = new DelegatingValueProvider(Instance =>
                    {
                        var Prop = Instance.GetType().GetProperty(Attr.PropCondicional,
                            BindingFlags.Instance |
                            BindingFlags.NonPublic |
                            BindingFlags.FlattenHierarchy);

                        var PropVal = Prop.GetValue(Instance);

                        if (PropVal is not null) return PropVal;

                        return Instance.GetType().GetProperty("Payload").GetValue(Instance);


                    });


                }

            }

            if (Property.AttributeProvider.GetAttributes(typeof(JsonNameTransform), true).Any())
            {
                var Attr = (JsonNameTransform)Property.AttributeProvider.GetAttributes(typeof(JsonNameTransform), true).First();
                if (!Attr.Nome.IsNullOrEmpty())
                {
                    Property.PropertyName = Attr.Nome;
                }
            }


            // Verifica se o atributo JsonIgnoreSeNull está presente na propriedade
            if (Property.AttributeProvider.GetAttributes(typeof(JsonIgnoreSeNullAttribute), true).Any())
            {
                // Define um valor para ignorar se a propriedade for null
                Property.ShouldSerialize = Instance =>
                {
                    var Value = Property.ValueProvider.GetValue(Instance);
                    return Value != null; // Ignora se o valor for null
                };
            }

            return Property;
        }

    }

    internal class DelegatingValueProvider : IValueProvider
    {
        private readonly Func<object, object> _getter;

        public DelegatingValueProvider(Func<object, object> getter)
        {
            _getter = getter;
        }

        public object GetValue(object target) => _getter(target);

        public void SetValue(object target, object value)
        {
            // Não vamos alterar a desserialização
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    internal class JsonIgnoreSeNullAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Property)]
    internal class JsonIgnoreCondicional : Attribute
    {
        public string PropCondicional { get; }


        public JsonIgnoreCondicional(string PropCondicional)
        {
            this.PropCondicional = PropCondicional;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    internal class JsonNameTransform : Attribute
    {
        public string Nome { get; }


        public JsonNameTransform(string Nome)
        {
            this.Nome = Nome;
        }
    }


}

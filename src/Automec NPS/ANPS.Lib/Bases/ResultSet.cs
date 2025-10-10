using System.Dynamic;

namespace ANPS.Lib.Bases
{
    public class ResultSet : DynamicObject, IResultSet
    {
        private readonly Dictionary<string, object> _Properties = new();

        public void Adicionar<T>(string PropNome, T Value) => _Properties[PropNome] = Value;

        public override bool TryGetMember(GetMemberBinder Binder, out object Result) => _Properties.TryGetValue(Binder.Name, out Result);

        public override bool TrySetMember(SetMemberBinder Binder, object Value)
        {
            _Properties[Binder.Name] = Value;
            return true;
        }

        public T Obter<T>(string PropertyName) => (T)_Properties[PropertyName];
    }
}

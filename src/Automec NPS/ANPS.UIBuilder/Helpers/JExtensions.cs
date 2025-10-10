using Newtonsoft.Json.Linq;

namespace ANPS.UIBuilder.Helpers
{
    internal static class JExtensions
    {
        public static T ValueOr<T>(this JObject J, string Key, T Padrao)
        {
            if (!J.TryGetValue(Key, StringComparison.OrdinalIgnoreCase, out var Tk)) return Padrao;

            try
            {
                return Tk.ToObject<T>();
            } catch (Exception)
            {
                return Padrao;
            }

        }


    }
}

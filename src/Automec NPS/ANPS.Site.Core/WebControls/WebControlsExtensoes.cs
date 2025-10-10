using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    internal static class WebControlsExtensoes
    {
        private static T GeEnumtAttribute<T>(this Enum Value) where T : Attribute
        {
            object[] CustomAttributes = Value.GetType().GetMember(Value.ToString())[0].GetCustomAttributes(typeof(T), false);
            return CustomAttributes.Length == 0 ? default(T) : (T)CustomAttributes[0];
        }

        /// <summary>
        /// Tradução de tamanhos Bootstrap (xsm, sm, normal, lg, xl 
        /// </summary>
        internal static string ObterBootstrapSz(this ControlSizes Valor, string Prefix = null, bool IgnorarTamanhoNormal = true)
        {
            BootstrapSzAttribute BtsAttr = Valor.GeEnumtAttribute<BootstrapSzAttribute>();
            var Sz = BtsAttr != null ? BtsAttr.Tamanho : string.Empty;

            if (!Prefix.IsNullOrEmpty())
            {
                Sz = Prefix + Sz;
            }

            if (IgnorarTamanhoNormal && Valor == ControlSizes.NORMAL)
            {
                Sz = string.Empty;
            }

            return Sz;

        }
    }
}

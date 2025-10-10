using System.Globalization;
using Serilog.Parsing;

namespace ANPS.Lib.Helpers
{
    public static class SerilogTemplateFormatter
    {
        public static string Render(string MessageTemplate, params object[] PropertyValues)
        {
            var Parser = new MessageTemplateParser();
            var Template = Parser.Parse(MessageTemplate);

            var Arg = 0;
            var Result = new System.Text.StringBuilder();

            foreach (var Token in Template.Tokens)
            {
                if (Token is TextToken Tk)
                {
                    Result.Append(Tk.Text);
                    continue;
                }

                if (Token is PropertyToken PropTk)
                {
                    var Val = Arg < PropertyValues.Length ? PropertyValues[Arg] : null;
                    Arg++;

                    var Str = FormatValue(Val, PropTk.Format);

                    if (PropTk.Alignment != null)
                    {
                        var Width = PropTk.Alignment?.Width ?? 0;
                        // Direção do Serilog: Left => alinha à esquerda (preenche à direita)
                        // Right => alinha à direita (preenche à esquerda)
                        Str = PropTk.Alignment?.Direction == AlignmentDirection.Left
                            ? Str.PadRight(Width)
                            : Str.PadLeft(Width);
                    }

                    Result.Append(Str);
                }
            }

            return Result.ToString();
        }


        private static string FormatValue(object Value, string Format)
        {
            if (Value is null) return "null";

            if (!string.IsNullOrEmpty(Format) && Value is IFormattable Formattable)
                return Formattable.ToString(Format, CultureInfo.CurrentCulture);

            return Value.ToString();
        }
    }
}

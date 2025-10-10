using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ANPS.Lib.Models
{
    //https://www.waretec.at/localizing-asp-net-core-5-apis-statically-typed/
    public class BadRequestPtBrLocalizacao : IConfigureOptions<MvcOptions>
    {
        #region Implementation of IConfigureOptions<in MvcOptions>

        public void Configure(MvcOptions Options)
        {
            Options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(X => $"O valor '{X}' é inválido.");
            Options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(X => $"O parâmetro '{X}' deve ser um número.");
            Options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(X => $"Um valor para o parâmetro '{X}' não foi fornecido.");
            Options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((X, Y) => $"O valor '{X}' não é válido para o parâmetro '{Y}'");
            Options.ModelBindingMessageProvider.SetMissingKeyOrValueAccessor(() => "Um valor é requerido.");
            Options.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(X => $"O valor fornecido para o parâmetro {X} é inválido.");
            Options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(X => $"O valor '{X}' é inválido.");
            Options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(X => $"O valor '{X}' é inválido.");
            Options.ModelBindingMessageProvider.SetNonPropertyUnknownValueIsInvalidAccessor(() => "O valor fornecido é inválido.");
            Options.ModelBindingMessageProvider.SetNonPropertyValueMustBeANumberAccessor(() => "O valor deve ser um número.");
            Options.ModelBindingMessageProvider.SetMissingRequestBodyRequiredValueAccessor(() => "O corpo da requisiçção não pode ser vazio pois é requerido.");
        }


        #endregion

    }
}

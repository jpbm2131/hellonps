using System.Reflection;
using ANPS.Lib.Rest;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Pnukee.Framework.Net;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ANPS.Lib.Swagger;

public class SwaggerResponseModelFilter : IOperationFilter
{
    public void Apply(OpenApiOperation Operation, OperationFilterContext Context)
    {

        var Attrs = Context.ApiDescription.ActionDescriptor.EndpointMetadata;

        if (Attrs.Any(X => X is IResponseCodeAttribute))
        {
            if (Attrs.FirstOrDefault(X => X is IResponseCodeAttribute) is IResponseCodeAttribute Codes)
            {
                var Filtrados = Operation.Responses.Where(X => Codes.ResponseCodes.Any(Y => Y.ToString().Equals(X.Key)));
                Operation.Responses.Clear();

                Filtrados.ForIn(X => Operation.Responses.Add(X.Key, X.Value));


                foreach (var Code in Codes.ResponseCodes)
                {
                    this.DefinirSchema(Code, Operation, Context);
                }
            }
        }



    }

    private void DefinirSchema(int Code, OpenApiOperation Operation, OperationFilterContext Context)
    {


        if (Code is 200 or 201)
        {
            Set200_201_Schema(Code, Operation, Context);
            return;
        }

        SetErrorSchema(Operation, Context, Code, TranslateCode(Code));

    }

    private string TranslateCode(int Code)
    {
        return Code switch
        {
            400 => "Requisição Inválida",
            401 => "Autenticação inválida",
            403 => "Acesso negado",
            404 => "Recurso não localizado",
            500 => "Erro interno ocorrido",
            _ => ReasonPhrases.GetReasonPhrase(Code)
        };
    }

    private void SetErrorSchema(OpenApiOperation Operation, OperationFilterContext Context, int Code, string Motivo)
    {
        Context.SchemaRepository.TryLookupByType(typeof(FakeResponseError), out var Schema);

        Schema ??= Context.SchemaGenerator.GenerateSchema(typeof(FakeResponseError), Context.SchemaRepository);

        var Responses = Operation.Responses.Where(X => X.Key == Code.ToString()).ToArray();
        if (Responses.Any())
        {
            foreach (var Item in Responses)
            {
                if (Item.Value.Description.IsNullOrEmpty())
                {
                    Item.Value.Description = Motivo;
                }
                Item.Value.Content.ForIn(x =>
                {
                    x.Value.Schema = Schema;
                    x.Value.Example = new OpenApiString(JsonConvert.SerializeObject(new FakeResponseError()));
                });

            }
        } else
        {
            var Content = new Dictionary<string, OpenApiMediaType>()
            {
                {"application/problem-json", new OpenApiMediaType { Schema = Schema } }
            };

            Content["application/problem-json"].Example = new OpenApiString(JsonConvert.SerializeObject(new FakeResponseError()));

            Operation.Responses.Add(Code.ToString(), new OpenApiResponse
            {
                Content = Content,
                Description = Motivo,
            });
        }


    }
    private void Set200_201_Schema(int Code, OpenApiOperation Operation, OperationFilterContext Context)
    {
        //Type argumentType = Context.MethodInfo.ReturnType.GetGenericArguments().First();
        //OpenApiSchema argumentSchema = Context.SchemaGenerator.GenerateSchema(argumentType, Context.SchemaRepository);
        var ReturnType = Context.MethodInfo.ReturnType;
        Context.SchemaRepository.TryLookupByType(ReturnType, out var Schema);

        if (Schema is null)
        {

            if (ReturnType.IsGenericType)
            {
                Type T;
                if (ReturnType.GetTypeInfo().Name.Equals(nameof(Task)) || (ReturnType.GetTypeInfo().BaseType is not null && ReturnType.GetTypeInfo().BaseType.Name.Equals(nameof(Task))))
                {
                    T = ReturnType.GetTypeInfo().GenericTypeArguments[0];
                    if (T.IsGenericType)
                    {
                        T = T.GenericTypeArguments[0];
                    }
                } else
                {
                    T = ReturnType.GetTypeInfo().GenericTypeArguments[0];
                }


                try
                {
                    var ResponseType = typeof(FakeResponse<>).MakeGenericType(T);
                    Schema = Context.SchemaGenerator.GenerateSchema(ResponseType, Context.SchemaRepository);

                } catch (Exception e)
                {
                    var Err = e;
                }

            }
        }

        var Responses = Operation.Responses.Where(x => x.Key == Code.ToString()).ToArray();
        if (Responses.Any())
        {
            foreach (var Item in Responses)
            {
                if (Item.Value.Description.IsNullOrEmpty())
                {
                    Item.Value.Description = (Code == 200) ? "Requisição efetuada com sucesso." : "Objeto criado com sucesso";
                }
                Item.Value.Content.ForIn(X => X.Value.Schema = Schema);
            }
        } else
        {
            var Content = new Dictionary<string, OpenApiMediaType>() { { "application/json", new OpenApiMediaType { Schema = Schema } } };
            Operation.Responses.Add(Code.ToString(), new OpenApiResponse
            {
                Content = Content,
                Description = (Code == 200) ? "Requisição efetuada com sucesso." : "Objeto criado com sucesso",
            });

        }
    }


}
public class FakeResponse<T> : IProtocolo<T> where T : class
{
    #region Implementation of IActionResult

    public Task ExecuteResultAsync(ActionContext context)
    {
        throw new NotSupportedException();
    }

    #endregion

    #region Implementation of IProtocolo<T>

    public string Proto => "SDProto";
    public int Version => 1;
    public bool Success => true;
    public T Payload { get; }

    #endregion
}
public class FakeResponseError
{
    // ReSharper disable InconsistentNaming
    public string proto => "SDProto";
    public int version => 1;
    public bool success => false;
    public string title => "Descrição do Erro";
    public string detail => "Detalhes do erro ocasionalmente poderão estar disponíveis";
    public string uIMessage => "Informações que deverão ser passadas à UI ocasionamelmente poderão estar disponíveis";
    public int errorCode => 0;
    public int status => 500;
    public string type => "htttps://url-de-info-do-erro.com";
    public string instance => "Endpoint de ocorrência do Erro";
    public string trackId => "00000000-0000-0000-0000-000000000000";
    // ReSharper restore InconsistentNaming
}
using ANPS.Lib.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ANPS.Lib.Swagger
{
    public class SwaggerTecViewFilter : IDocumentFilter
    {
        private readonly IHttpContextAccessor _HttpContext;
        public SwaggerTecViewFilter(IHttpContextAccessor HTTPContextAccessor) => _HttpContext = HTTPContextAccessor;

        #region Implementation of IDocumentFilter

        public void Apply(OpenApiDocument SwaggerDoc, DocumentFilterContext Context)
        {
            List<string> PathToRemove = [];


            foreach (var Item in Context.ApiDescriptions)
            {
                var EhTec = Item.CustomAttributes().OfType<TecViewAttribute>().Any();

                if (EhTec)
                {
                    if (_HttpContext?.HttpContext is null || !_HttpContext.HttpContext.Request.Cookies.ContainsKey(Constants.SWAGGER_TECH_COOKIE))
                    {
                        PathToRemove.Add("/" + Item.RelativePath);
                    }

                }
            }

            PathToRemove.ForEach(X => { SwaggerDoc.Paths.Remove(X); });
        }

        #endregion
    }

}

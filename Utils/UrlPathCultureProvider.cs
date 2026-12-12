using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Localization;

namespace PrintABC.Utils
{
    public class UrlPathCultureProvider : RequestCultureProvider
    {
        public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
        {
            var routeValues = httpContext.GetRouteData().Values;
            var culture = routeValues["culture"]?.ToString();

            if (string.Equals(culture, "ru", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult("ru"));
            }

            //404 and error pages are re-executed on their own path: take the language of the original address (audit 12.12, items 24–25)
            var originalPath = httpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath
                ?? httpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;
            if (originalPath != null && (originalPath.Equals("/ru", StringComparison.OrdinalIgnoreCase)
                || originalPath.StartsWith("/ru/", StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult("ru"));
            }

            //default to hebrew otherwise
            return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult("he"));
        }
    }
}

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Razor;
using PrintABC.Services;
using PrintABC.Utils;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrintABC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            builder.Services.AddRazorPages(options =>
            {
                //detect whether website urls are prefixed with /ru/
                options.Conventions.AddFolderRouteModelConvention("/", model =>
                {
                    foreach (var selector in model.Selectors.ToList())
                    {
                        var template = selector.AttributeRouteModel?.Template;

                        model.Selectors.Add(new SelectorModel
                        {
                            AttributeRouteModel = new AttributeRouteModel
                            {
                                Template = "{culture:regex(^(ru)$)}/" + template
                            }
                        });
                    }
                });
            })
            .AddMvcOptions(
            options =>
            {
                options.ModelBinderProviders.Insert(0, new InvariantDecimalModelBinderProvider());
            })
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower)))
            .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
            .AddDataAnnotationsLocalization();
			
			builder.Services.AddAntiforgery(o => o.Cookie.Name = "__session");

            builder.Services.AddSingleton<StickerCalculatorService>();
            builder.Services.AddSingleton<CatalogCalculatorService>();

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[]
                {
                    new CultureInfo("he"),
                    new CultureInfo("ru")
                };

                options.DefaultRequestCulture = new RequestCulture("he");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;

                //remove default providers (cookies, headers, query string)
                options.RequestCultureProviders.Clear();

                //only using the path provider
                options.RequestCultureProviders.Add(new UrlPathCultureProvider());
            });

            builder.Services.Configure<ForwardedHeadersOptions>(o =>
            {
                o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
                o.AllowedHosts = new List<string>
                {
                    "printabc.co.il", "www.printabc.co.il",
                    "*.run.app", "*.web.app", "*.firebaseapp.com", "*.azurewebsites.net", "localhost"
                };
                o.KnownIPNetworks.Clear();
                o.KnownProxies.Clear();
            });

            //gzip/br for HTML, JSON, CSS, JS
            builder.Services.AddResponseCompression(o => o.EnableForHttps = true);

            builder.Services.AddHsts(o => o.MaxAge = TimeSpan.FromDays(365));

            var app = builder.Build();

            app.UseResponseCompression();

            app.UseForwardedHeaders();

            //www.printabc.co.il -> https://printabc.co.il (same path and query), one hop together with path normalization
            app.Use(async (ctx, next) =>
            {
                if (SeoUrls.IsWwwHost(ctx.Request))
                {
                    var path = ctx.Request.Path.Value ?? "/";
                    var isRead = HttpMethods.IsGet(ctx.Request.Method) || HttpMethods.IsHead(ctx.Request.Method);
                    if (isRead && !Path.HasExtension(path))
                        path = LegacyUrls.Target(path) ?? SeoUrls.Normalize(path);
                    var url = "https://" + SeoUrls.CanonicalHost + ctx.Request.PathBase.ToUriComponent()
                        + new PathString(path).ToUriComponent() + ctx.Request.QueryString.ToUriComponent();
                    //308 keeps the method and body for non-GET requests
                    ctx.Response.Redirect(url, permanent: true, preserveMethod: !isRead);
                    return;
                }
                await next();
            });

            app.Use(async (ctx, next) =>
            {
                var path = ctx.Request.Path.Value ?? "/";
                if ((HttpMethods.IsGet(ctx.Request.Method) || HttpMethods.IsHead(ctx.Request.Method)) && !Path.HasExtension(path))
                {
                    var normalized = LegacyUrls.Target(path) ?? SeoUrls.Normalize(path);
                    if (normalized != path)
                    {
                        //Location must be ASCII: percent-encode Hebrew/Cyrillic (otherwise Kestrel throws -> 500)
                        ctx.Response.Redirect(new PathString(normalized).ToUriComponent() + ctx.Request.QueryString.ToUriComponent(), permanent: true);
                        return;
                    }
                }
                await next();
            });

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/NotFound");

            app.UseHttpsRedirection();

            //do not index the testing environment
            app.Use(async (ctx, next) =>
            {
                if (IsTestHost(ctx.Request))
                    ctx.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
                ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
                ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                ctx.Response.Headers["X-Frame-Options"] = "DENY";
                ctx.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
                //static .txt (llms.txt) is served as bare "text/plain": declare UTF-8 for the Hebrew/Russian text
                ctx.Response.OnStarting(() =>
                {
                    if (ctx.Response.ContentType == "text/plain")
                        ctx.Response.ContentType = "text/plain; charset=utf-8";
                    return Task.CompletedTask;
                });
                await next();
            });

            app.UseRouting();
            //after routing so that the information is available
            app.UseRequestLocalization();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.MapGet("/robots.txt", (HttpRequest req) =>
            {
                var text = IsTestHost(req)
                    ? "User-agent: *\nDisallow: /\n"
                    : $"User-agent: *\nAllow: /\n\nSitemap: {SeoUrls.BaseUrl(req)}/sitemap.xml\n";
                return Results.Text(text, "text/plain; charset=utf-8");
            });
            app.MapGet("/sitemap.xml", (HttpRequest req) =>
            {
                var baseUrl = SeoUrls.BaseUrl(req);
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" xmlns:xhtml=\"http://www.w3.org/1999/xhtml\">");
                foreach (var he in SeoUrls.Pages)
                {
                    var ru = SeoUrls.RussianPath(he);
                    foreach (var loc in new[] { he, ru })
                    {
                        sb.AppendLine("  <url>");
                        sb.AppendLine($"    <loc>{baseUrl}{loc}</loc>");
                        sb.AppendLine($"    <xhtml:link rel=\"alternate\" hreflang=\"he\" href=\"{baseUrl}{he}\"/>");
                        sb.AppendLine($"    <xhtml:link rel=\"alternate\" hreflang=\"ru\" href=\"{baseUrl}{ru}\"/>");
                        sb.AppendLine($"    <xhtml:link rel=\"alternate\" hreflang=\"x-default\" href=\"{baseUrl}{he}\"/>");
                        sb.AppendLine("  </url>");
                    }
                }
                sb.AppendLine("</urlset>");
                return Results.Text(sb.ToString(), "application/xml; charset=utf-8");
            });

            app.Run();
        }

        private static bool IsTestHost(HttpRequest req) =>
            req.Host.Host.EndsWith(".run.app", StringComparison.OrdinalIgnoreCase)
            || req.Host.Host.EndsWith(".azurewebsites.net", StringComparison.OrdinalIgnoreCase)
            || req.Host.Host.EndsWith(".web.app", StringComparison.OrdinalIgnoreCase)
            || req.Host.Host.EndsWith(".firebaseapp.com", StringComparison.OrdinalIgnoreCase);
    }
}

namespace PrintABC.Utils
{
    /// <summary>
    /// One address per page for search engines
    /// lowercase, no trailing slash, Hebrew without prefix and Russian under /ru.
    /// </summary>
    public static class SeoUrls
    {
        //public pages that go into sitemap.xml (Hebrew paths; Russian = "/ru" + path)
        public static readonly string[] Pages =
        {
            "/", "/stickers", "/business-cards", "/catalogs", "/flyers", "/pinkasim", "/envelopes", "/events",
            "/rollup", "/banners", "/about", "/file-requirements", "/order-terms", "/terms", "/privacy", "/accessibility"
        };

        public static string BaseUrl(HttpRequest request) => $"{request.Scheme}://{request.Host}";

        public const string CanonicalHost = "printabc.co.il";

        /// <summary>
        /// True when the visitor came to www.printabc.co.il (such requests get a 301 to the domain without www).
        /// Behind Firebase Hosting the original host is in X-Forwarded-Host (already applied to Request.Host
        /// by UseForwardedHeaders); x-fh-requested-host is checked as a fallback.
        /// </summary>
        public static bool IsWwwHost(HttpRequest request)
        {
            const string www = "www." + CanonicalHost;
            if (string.Equals(request.Host.Host, www, StringComparison.OrdinalIgnoreCase)) return true;
            var fh = request.Headers["x-fh-requested-host"].ToString();
            if (string.IsNullOrEmpty(fh)) return false;
            var host = fh.Split(',')[0].Trim();
            var colon = host.IndexOf(':');
            if (colon >= 0) host = host.Substring(0, colon);
            return string.Equals(host, www, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Normalized path: lowercase and without a trailing slash ("/" stays "/").
        /// </summary>
        public static string Normalize(string? path)
        {
            var p = string.IsNullOrEmpty(path) ? "/" : path.ToLowerInvariant();
            if (p.Length > 1) p = p.TrimEnd('/');
            return p.Length == 0 ? "/" : p;
        }

        /// <summary>
        /// Hebrew path of the page for any request path ("/ru/stickers" -> "/stickers", "/ru" -> "/").
        /// </summary>
        public static string HebrewPath(string? path)
        {
            var p = Normalize(path);
            if (p == "/ru") return "/";
            return p.StartsWith("/ru/") ? p.Substring(3) : p;
        }

        public static string RussianPath(string hebrewPath) => hebrewPath == "/" ? "/ru" : "/ru" + hebrewPath;
    }
}
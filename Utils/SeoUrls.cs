namespace PrintABC.Utils
{
    /// <summary>
    /// One address per page for search engines (audit 12.12, items 16–17):
    /// lowercase, no trailing slash, Hebrew without prefix and Russian under /ru.
    /// </summary>
    public static class SeoUrls
    {
        //public pages that go into sitemap.xml (Hebrew paths; Russian = "/ru" + path)
        public static readonly string[] Pages =
        {
            "/", "/stickers", "/business-cards", "/catalogs", "/pinkasim", "/envelopes", "/events",
            "/rollup", "/banners", "/about", "/file-requirements", "/order-terms", "/terms", "/privacy", "/accessibility"
        };

        public static string BaseUrl(HttpRequest request) => $"{request.Scheme}://{request.Host}";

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

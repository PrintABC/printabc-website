namespace PrintABC.Utils
{
    /// <summary>
    /// 301 redirects from the old printabc.co.il site (ASP.NET MVC, until 2026) to the new pages,
    /// so search engines and old links keep working after the domain moves.
    /// Russian versions: old /ru/... -> new /ru/...
    /// </summary>
    public static class LegacyUrls
    {
        private static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
        {
            ["/category/stickers"] = "/stickers",
            ["/category/businesscards"] = "/business-cards",
            ["/category/envelopes"] = "/envelopes",
            ["/category/pinkasim"] = "/pinkasim",
            ["/category/cards"] = "/events",
            ["/category/weddingcards"] = "/events",
            ["/home/about"] = "/about",
            ["/home/terms"] = "/terms",
            ["/home/contact"] = "/",
            ["/home/price"] = "/",
            ["/home"] = "/",
            ["/home/index"] = "/",
        };

        /// <summary>
        /// New path for an old site path, or null if the path is not an old one.
        /// </summary>
        public static string? Target(string? path)
        {
            var p = SeoUrls.Normalize(path);
            var ru = p == "/ru" || p.StartsWith("/ru/");
            var rest = ru ? (p == "/ru" ? "/" : p.Substring(3)) : p;
            if (!Map.TryGetValue(rest, out var target)) return null;
            return ru ? SeoUrls.RussianPath(target) : target;
        }
    }
}

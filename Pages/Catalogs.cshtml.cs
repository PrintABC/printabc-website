using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using PrintABC.Data;
using PrintABC.Services;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using static PrintABC.Services.CatalogCalculatorService;
using static PrintABC.Utils.Helpers;

namespace PrintABC.Pages
{

    public class CatalogsModel : PageModel, IWhatsappSendable
    {
        private readonly CatalogCalculatorService catalogCalculatorService;

        private readonly IStringLocalizer L;

        public CatalogsModel(IStringLocalizerFactory factory, CatalogCalculatorService _catalogCalculatorService)
        {
            catalogCalculatorService = _catalogCalculatorService;
            //matches the catalogs page resources
            L = factory.Create("Pages.catalogs", this.GetType().Assembly.GetName().Name!);
        }

        const int MIN_QUANTITY = 6, MAX_QUANTITY = 100_000;

        [BindProperty(SupportsGet = true)] public CatalogSize Format { get; set; } = CatalogSize.A4;
        [BindProperty(SupportsGet = true)] public CatalogBinding Binding { get; set; } = CatalogBinding.Staple;
        [BindProperty(SupportsGet = true)] public int InnerPageCount { get; set; } = 12;
        [BindProperty(SupportsGet = true)] public int InnerPaper { get; set; } = 130;
        [BindProperty(SupportsGet = true)] public bool HasCover { get; set; } = true;
        [BindProperty(SupportsGet = true)] public int CoverPaper { get; set; } = 250;
        [BindProperty(SupportsGet = true)] public string CoverPrint { get; set; } = "44";
        [BindProperty(SupportsGet = true)] public LaminationType Lamination { get; set; } = LaminationType.None;
        [BindProperty(SupportsGet = true), Range(MIN_QUANTITY, MAX_QUANTITY, ConvertValueInInvariantCulture = true, ParseLimitsInInvariantCulture = true)] public int Quantity { get; set; } = 100;


        public CatalogQuoteResponse? response;

        public string WhatsappMessage { get; set; } = "";
        public IActionResult OnPostCalculate()
        {
            if (!ModelState.IsValid)
            {
                var key = ModelState.Where(kv => kv.Value!.Errors.Count > 0)
                    .Select(kv => kv.Key).FirstOrDefault() ?? "";
                var attempted = ModelState[key]?.AttemptedValue;
                bool isInt = int.TryParse(attempted, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n);
                string code = key switch
                {
                    "Quantity" => !isInt ? "qty_int" : n < MIN_QUANTITY ? "qty_min" : n > MAX_QUANTITY ? "qty_max" : "generic",
                    "InnerPageCount" => !isInt ? "pages_int" : "generic",
                    "Format" => "bad_format",
                    "Binding" => "bad_binding",
                    "Lamination" => "bad_lamination",
                    _ => "generic"
                };

                return new JsonResult(new
                {
                    success = false,
                    data = new CatalogQuoteResponse { Status = ValidationStatus.ValidationError, ErrorCode = code }
                });
            }

            var quoteRequest = BuildQuoteRequest();
            response = catalogCalculatorService.Calculate(quoteRequest);
            CreateMessage();
            return new JsonResult(new { success = response.Status != ValidationStatus.ValidationError, data = response, wpmessage = WHATSAPP_URL + WhatsappMessage });

        }

        private CatalogQuoteRequest BuildQuoteRequest()
        {
            return new CatalogQuoteRequest(
                Format,
                Binding,
                InnerPageCount,
                InnerPaper,
                HasCover,
                CoverPaper,
                CoverPrint,
                Lamination,
                Quantity);
        }

        public void CreateMessage()
        {
            var sb = new StringBuilder();
            string newline = "%0a";
            sb.Append(L["msg_hello"]);
            sb.Append(newline);
            sb.Append($"{L["msg_format"]}: {Format.ToString()}, {L[Binding.ToString().ToLower()]}");
            sb.Append(newline);
            sb.Append($"{L["msg_inner"]}: {InnerPageCount} {L["page"]}, {L["innerpaper_" + InnerPaper]}");
            sb.Append(newline);
            if (HasCover)
            {
                string coverprint = (CoverPrint == "44") ? "4%2B4" : "4%2B0";
                string lam = Lamination switch
                {
                    LaminationType.None => L["no_lamination"],
                    LaminationType.Gloss => $"{L["lamination"]} {L["lamination_gloss"].ToString().ToLower()}",
                    LaminationType.Matte => $"{L["lamination"]} {L["lamination_matte"].ToString().ToLower()}",
                    _ => L["no_lamination"]
                };
                sb.Append($"{L["msg_cover"]}: {L["cover_paper_hint"]} {L["cover_paper_" + CoverPaper]}, {L["print"]} {coverprint}, {lam}");
            }
            else
                sb.Append($"{L["msg_cover"]}: {L["msg_no_cover"]}");
            sb.Append(newline);
            sb.Append($"{L["msg_quantity"]}: {Quantity} {L["unit"]}");
            sb.Append(newline);
            if (response!.Status == ValidationStatus.ManualQuote)
                sb.Append(L["msg_ask"]);
            else
            {
                //preliminary sum + confirmation after the file check (audit 12.12, item 6)
                sb.Append(string.Format(L["msg_price_line"], response.PriceIncVatIls));
                sb.Append(newline);
                sb.Append(L["msg_confirm"]);
            }
            sb.Append(newline);
            sb.Append(L["msg_file_whatsapp"]);
            WhatsappMessage = sb.ToString();

        }
    }
}

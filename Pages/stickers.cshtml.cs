using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using PrintABC.Data;
using PrintABC.Services;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using static PrintABC.Services.StickerCalculatorService;
using static PrintABC.Utils.Helpers;


namespace PrintABC.Pages
{
    public class StickersModel : PageModel, IWhatsappSendable
    {
        private readonly StickerCalculatorService stickerCalculatorService;
        private readonly IStringLocalizer L;

        public StickersModel(IStringLocalizerFactory factory, StickerCalculatorService _stickerCalculatorService)
        {
            stickerCalculatorService = _stickerCalculatorService;
            //matches the stickers page resources
            L = factory.Create("Pages.stickers", this.GetType().Assembly.GetName().Name!);
        }
        public string[] ShapeHTML =
        [
            "<svg class=\"icon\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\"><circle cx=\"12\" cy=\"12\" r=\"8\" /></svg>",
            "<svg class=\"icon\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\"><rect x=\"4\" y=\"6\" width=\"16\" height=\"12\" rx=\"1.5\" /></svg>",
            "<svg class=\"icon\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\"><path d=\"M6 8c2-4 7-4 8-1s5 1 5 5-4 7-8 6-9 1-9-4 2-3 4-6z\" /></svg>"
        ];

        [BindProperty(SupportsGet = true)] public StickerMaterial Material { get; set; } = StickerMaterial.Paper;
        [BindProperty(SupportsGet = true)] public ShapeType Shape { get; set; } = ShapeType.Circle;
        [BindProperty(SupportsGet = true), Range(typeof(decimal), "0.1", "100", ConvertValueInInvariantCulture = true, ParseLimitsInInvariantCulture = true)] public decimal DiameterCm { get; set; } = 5.0m;
        [BindProperty(SupportsGet = true), Range(typeof(decimal), "0.1", "100", ConvertValueInInvariantCulture = true, ParseLimitsInInvariantCulture = true)] public decimal WidthCm { get; set; } = 5.0m;
        [BindProperty(SupportsGet = true), Range(typeof(decimal), "0.1", "100", ConvertValueInInvariantCulture = true, ParseLimitsInInvariantCulture = true)] public decimal HeightCm { get; set; } = 5.0m;
        [BindProperty(SupportsGet = true), Range(1, 1_000_000, ConvertValueInInvariantCulture = true, ParseLimitsInInvariantCulture = true)] public int Quantity { get; set; } = 250;
        [BindProperty(SupportsGet = true)] public CutMode CutMode { get; set; } = CutMode.Normal;

        public StickerQuoteResponse? response;

        public string WhatsappMessage { get; set; } = "";

        public IActionResult OnPostCalculate()
        {
            //only validate the size fields of the selected shape
            if (Shape == ShapeType.Circle)
            {
                ModelState.Remove(nameof(WidthCm));
                ModelState.Remove(nameof(HeightCm));
            }
            else
            {
                ModelState.Remove(nameof(DiameterCm));
            }

            if (!ModelState.IsValid)
            {
                var key = ModelState.Where(kv => kv.Value!.Errors.Count > 0)
                    .Select(kv => kv.Key).FirstOrDefault() ?? "";
                var code = key switch
                {
                    nameof(Quantity) => "qty",
                    nameof(DiameterCm) or nameof(WidthCm) or nameof(HeightCm) => "size",
                    _ => "input"
                };
                return new JsonResult(new
                {
                    success = false,
                    data = new StickerQuoteResponse { Status = ValidationStatus.ValidationError, ErrorCode = code }
                });
            }

            //size must be entered with a 0.1 cm step: check the original value, never round it (audit 12.12, item 3)
            bool badStep = Shape == ShapeType.Circle
                ? BadStep(DiameterCm)
                : BadStep(WidthCm) || BadStep(HeightCm);
            if (badStep)
            {
                return new JsonResult(new
                {
                    success = false,
                    data = new StickerQuoteResponse { Status = ValidationStatus.ValidationError, ErrorCode = "size_step" }
                });
            }

            var quoteRequest = BuildQuoteRequest();
            response = stickerCalculatorService.Calculate(quoteRequest);
            CreateMessage();
            return new JsonResult(new { success = response.Status != ValidationStatus.ValidationError, data = response, wpmessage = WHATSAPP_URL + WhatsappMessage });

        }

        private StickerQuoteRequest BuildQuoteRequest()
        {
            return new StickerQuoteRequest(
                Material,
                Shape,
                DiameterMm: DiameterCm * 10m,
                WidthMm: WidthCm * 10m,
                HeightMm: HeightCm * 10m,
                Quantity,
                CutMode
            );
        }
        private static bool BadStep(decimal value) => value != Math.Round(value, 1);

        public void CreateMessage()
        {
            string size = Shape == ShapeType.Circle ? $"{L["size_diameter"]} {DiameterCm.ToInvariantString()}" : $"{WidthCm.ToInvariantString()}x{HeightCm.ToInvariantString()}";

            var sb = new StringBuilder();
            string newline = "%0a";
            sb.Append(L["msg_hello"]);
            sb.Append(newline);
            sb.Append(string.Format(L["msg_material"], L[Material.ToString().ToLower()]));
            sb.Append(newline);
            sb.Append(string.Format(L["msg_shape"], L[$"shape_{Shape.ToString().ToLower()}"], size));
            sb.Append(newline);
            sb.Append(string.Format(L["msg_qty"], Quantity));
            sb.Append(newline);
            sb.Append(string.Format(L["msg_cut"], L[$"cutting_{CutMode.ToString().ToLower()}"]));
            sb.Append(newline);
            if (response!.Status == ValidationStatus.ManualQuote)
            {
                //above the auto-price limit: send the parameters without a price (audit 12.12, item 4)
                sb.Append(L["msg_ask"]);
            }
            else
            {
                sb.Append(string.Format(L["msg_price"], response.PriceIncVatIls));
                sb.Append(newline);
                sb.Append(L["msg_confirm"]);
            }
            sb.Append(newline);
            sb.Append(L["msg_file_whatsapp"]);
            WhatsappMessage = sb.ToString();

        }
    }
}

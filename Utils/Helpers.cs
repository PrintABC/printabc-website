﻿using System.Globalization;

namespace PrintABC.Utils
{
    public static class Helpers
    {
        public enum ValidationStatus
        {
            Ready,
            ManualQuote,
            ValidationError
        }

        public enum OrderType
        {
            Stickers = 0,
        }

        public const string PHONE_NUMBER = "972508494172";
        public const string LANDLINE = "97298874680";
        public const string WHATSAPP_URL = $"https://api.whatsapp.com/send/?phone={PHONE_NUMBER}&text=";

        public static string ToInvariantString(this IConvertible value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
        public static int CeilDiv(int a, int b) => (a + b - 1) / b;

        // Цена клиенту целыми ₪. В иврите число и ₪ обёрнуты в LRM (U+200E),
        // иначе ₪ встаёт слева от числа («₪ 165»). На русском LRM не нужен.
        public static string Money(int p) =>
            CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? $"\u200E{p} ₪\u200E" : $"{p} ₪";
    }

    // Нижняя панель телефона на странице заказа: «Итого … | Заказать →».
    // Страница включает её так: ViewData["BottomBar"] = new BottomBarModel(...).
    // Итог и ссылку панели ([data-bar-total], [data-bar-ok]) обновляет скрипт страницы.
    public record BottomBarModel(string Label, string Arrow);
}

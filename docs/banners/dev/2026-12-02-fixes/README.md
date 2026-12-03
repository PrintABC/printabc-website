# Баннеры (/banners): исправления по ревью 24.11 и 02.12

Для разработчика. По каждому пункту: что было не так и что сделано. Код — в этом PR, в нём комментарии на русском.
База — `18263ad` (feature/initial-site). Ревью: [24.11](https://github.com/PrintABC/printabc-website/blob/claude/project-thread-rrsoja/docs/reviews/2026-11-24-banners-review.md), [02.12](https://github.com/PrintABC/printabc-website/blob/claude/project-thread-rrsoja/docs/reviews/2026-12-02-banners-review.md). ТЗ — `docs/banners/tz.md` v1.0.1 (ветка PR #15).

Правила разработчика 15.11 соблюдены: JS inline в `Pages/Banners.cshtml`, `BannersModel` пустой, ставки в `data-*`, ссылка — общая `WHATSAPP_URL`. Формулу расчёта не трогали.

## Общие файлы (закрывают пункты и на других страницах)

### Б1. Нижняя панель телефона вела на /stickers
- Было: `_BottomBar.cshtml` всегда выводил «Рассчитать цену наклеек» → `/stickers`; `ViewData["BottomBar"]` никто не читал. При ошибке ввода панель оставалась активной.
- Сделано:
  - `Utils/Helpers.cs`: `public record BottomBarModel(string Label, string Arrow);`
  - `_BottomBar.cshtml`: если страница задала `ViewData["BottomBar"]`, выводится «Итого … | Заказать →» (`data-bar-total`, `data-bar-ok`), иначе — старая панель без изменений (на /stickers и других страницах всё как раньше).
  - Ключ `total` («סה״כ» / «Итого») в `_BottomBar.{he,ru}.resx`.
  - В `Banners.cshtml`: `ViewData["BottomBar"] = new PrintABC.Utils.BottomBarModel(L["bar_order"].Value, isRtl ? "←" : "→");`, ключ `bar_order` «להזמנה» / «Заказать».
  - Итог и ссылку панели ставит скрипт страницы (`barTotal`, `setOrder()`): та же ссылка, что у «Заказать в WhatsApp», при ошибке обе неактивны.
- Чтобы включить панель на другой странице (ролл-апы, конверты, мероприятия, бухкнижки): одна строка `ViewData["BottomBar"]` + ключ `bar_order` + 2 строки JS (`barTotal.textContent = …`, `barOk` в `setOrder`).

### В1 (Razor-часть). `Helpers.Money(int)`
- `Money(165)` → he `‎165 ₪‎` (LRM вокруг), ru `165 ₪`. Без LRM в иврите знак ₪ встаёт слева («₪ 165»).

### В4. Меню ☰ без новых страниц
- `_Header.cshtml`: добавлены бухкнижки, конверты, мероприятия, ролл-апы, баннеры (порядок как в макете); у текущей страницы `aria-current="page"` (функция `Cur()`). Ключи в `_Header.{he,ru}.resx`.

### В5. Футер: мёртвая ссылка и не та подпись
- `_Footer.cshtml`: `<a href="/banners">` вместо `href="#"`. `_Footer.he.resx`: `banners` = «שמשונית». Заодно М3 ролл-апов: `rollups` (футер) и `rollup` (`_Breadcrumbs.he.resx`) = «רול אפ».

### М2. Фокус уходил под нижнюю панель
- `base.css`: на ≤767.98px `scroll-padding-bottom: calc(var(--bar-h) + 16px)` (было 16px при панели 72px).

### Решение владельца 02.12: «после подтверждения заказа»
- `_OrderNote.{he,ru}.resx`: «после утверждения макета» → «после подтверждения заказа» (he «מאישור ההגהה» → «מאישור ההזמנה»), в двух местах текста. Баннеры (и другие товары) печатаются по готовому файлу клиента, макет на утверждение присылается не всегда.
- PayBox: владелец 03.12 подтвердил, что принимает. `_OrderNote` уже его называет; в `pay` баннеров (блок «Получение и оплата») добавлен PayBox: «Bit, PayBox или перевод» / «Bit, PayBox או העברה בנקאית» (М7 закрыт).

## Страница `Pages/Banners.cshtml` и `Banners.{he,ru}.resx`

### В1. Иврит: «₪ 165» вместо «165 ₪»
- JS: `money(p)` (то же, что `Helpers.Money`) для цены за шт., итога, панели и текста WhatsApp.
- resx he: `meta_description` и `banners_description` — «החל מ-‎130 ₪‎» с LRM, как в ТЗ §8.

### В2. Текст WhatsApp на ручных `%0a`
- Было: один шаблон `whatsapp_template` с `%0a` и переводами строк, без `encodeURIComponent`; строка про 📎 разрывалась; `&`, `#`, `%` в тексте сломали бы ссылку.
- Сделано: удалены `whatsapp_template`, `wa_fin_e/_n`, `wa_price_one/_many`; добавлены 9 ключей ТЗ §8: `wa_hello, wa_mat, wa_size, wa_fin_eyelets, wa_fin_none, wa_qty, wa_price, wa_price_n, wa_file`. Скрипт склеивает строки через `"\n"` и кодирует один раз `encodeURIComponent`. Ссылки «больше 10» (`Uri.EscapeDataString` в Razor) и «большой размер» (`encodeURIComponent`) тоже кодируются.

### В3. Выбор терялся после F5 и «Назад»
- `save()` / `restore()` с `sessionStorage["printabc-banners"] = "w|h|e|q"` (ТЗ §3): сохраняется только верный выбор, мусор → 100×70, с люверсами, 1 шт. Восстановление при загрузке и на `pageshow` (bfcache). Доступ к хранилищу в `try/catch`.

### М1. «Вопрос?» вёл на wa.me
- `href="@WHATSAPP_URL"` + `target="_blank" rel="noopener noreferrer"`.

### М4. Без JS сводка и площадь были пустыми, у «Заказать» `href="#"`
- Razor выводит значения по умолчанию: сводка, площадь «0,70 м² · считается как 1 м²», цена `@Money(165)`; у `#bn-next` `href="@WHATSAPP_URL"`.

### М5. При ошибке количества площадь не сбрасывалась
- При любой ошибке площадь «—».

### М6. Разметка сводки отличалась от макета
- `<p class="cat-summary" data-summary>` без `<strong>` (вес шрифта как в макете), `data-area`, `data-unit` добавлены (id оставлены — на них завязан скрипт). Удалены неиспользуемая `dir` и BOM.

## Не входит
- Тексты «Условий использования» про «утверждение макета» — отдельная правка юридического текста.
- hreflang/canonical в `_Layout` — общий пункт (В7 бухкнижек).

## Проверка (сделано 02.12)
- `dotnet build`: 0 предупреждений, 0 ошибок.
- Тесты ТЗ §7 T01–T20 (включая T17a–e, T18, T18b, T18c, T19 ×3), he и ru, 390 px: все прошли. Скрипт Playwright — `tests-banners.js` (сайт на `http://localhost:5211`).
- Раскодированный текст WhatsApp T01/T02/T11 совпадает с ТЗ §5.1 построчно, he «מחיר: ‎165 ₪‎»; ссылка панели = ссылке кнопки.
- Меню ☰: пункт «שמשונית» / «Баннеры» с `aria-current`; футер → `/banners`, `/ru/banners`.
- /stickers: нижняя панель как раньше. Ошибок в консоли нет, горизонтальной прокрутки на 390 нет.

Скриншоты: `he-390.png`, `he-1440.png`, `ru-390.png`, `ru-1440.png`.

# Ролл-апы (/rollup): исправления по ревью 22.11 и 02.12

Для разработчика. По каждому пункту: что было не так и что сделано. Код — в этом PR, комментарии в коде на русском.
База — PR #22 (баннеры, `claude/project-thread-rrsoja-fixes` поверх `18263ad`): в нём уже исправлены общие файлы. Здесь меняется только страница ролл-апов и её стили.
Ревью: [22.11](https://github.com/PrintABC/printabc-website/blob/claude/project-thread-gg12d9/docs/reviews/2026-11-22-rollup-review.md), [02.12](https://github.com/PrintABC/printabc-website/blob/claude/project-thread-gg12d9/docs/reviews/2026-12-02-rollup-review.md). ТЗ — `docs/rollup/tz.md` v1.0.1 (ветка PR #13).

Правила разработчика 15.11 соблюдены: JS inline в `Pages/Rollup.cshtml`, `RollupModel` пустой, цены в `data-price`, ссылка — общая `WHATSAPP_URL`.

## Закрыто общими файлами из PR #22 (здесь только подключено)

- **Б1. Нижняя панель вела на /stickers.** В `Rollup.cshtml`: `ViewData["BottomBar"] = new BottomBarModel(L["bar_order"].Value, isRtl ? "←" : "→")`, ключ `bar_order` («להזמנה» / «Заказать»). Скрипт ставит в панель итог и ту же ссылку, что у «Заказать в WhatsApp».
- **В5. Меню ☰ без «Ролл-апов».** Пункт добавлен в `_Header.cshtml` в PR #22.
- **М2. scroll-padding-bottom 16px.** `base.css` в PR #22.
- **М3. «רול-אפים» в крошке и футере.** `_Breadcrumbs.he.resx`, `_Footer.he.resx` = «רול אפ» в PR #22.

## Страница

### В1. Стили `ru-*` лежали в `base.css`
- Было: блок в `base.css`, а `components.css` подключается позже, и `.pill` перебивал `.ru-qty`: кнопки количества — овалы высотой 44px, «ליחידה» вылезал за рамку.
- Сделано: блок перенесён в конец `wwwroot/css/pages.css` (как в макете). Теперь кнопки 3 в ряд, радиус 12px, высота ≥ 96px.

### В2. Иврит: «₪ 280» вместо «280 ₪»
- Razor: `@Money(280)` (из `Helpers.Money`, PR #22) на кнопках и в итоге.
- JS: `money(p)` — то же самое для итога, панели и текста WhatsApp.
- resx he: `meta_description`, `rollup_description` — цены обёрнуты в LRM (U+200E), как в ТЗ §8.

### В3. Текст WhatsApp на ручных `%0a`, разрыв перед 📎
- Было: один ключ `whatsapp_template` с `%0a`/`%2B` и лишним переносом перед 📎.
- Сделано: ключи `wa_hello`, `wa_size`, `wa_kit`, `wa_qty` (`{n}`), `wa_price` (`{price}`), `wa_file` в `Rollup.{he,ru}.resx`. Скрипт соединяет их `"\n"` и кодирует одним `encodeURIComponent`. `whatsapp_template` удалён. Текст = ТЗ §5.1.

### В4. «Назад» и F5 сбрасывали выбор
- Сделано: `sessionStorage["printabc-rollup"]` = `"1"|"2"|"3"`, запись в `try/catch`. Чтение при загрузке и на `pageshow`; любое другое значение → 1 шт.

### М1. «Вопрос?» вёл на wa.me
- Сделано: `href="@WHATSAPP_URL"`.

### М4. «Больше 3» без кодирования, у кнопки заказа `href="#"`
- Сделано: `WHATSAPP_URL + Uri.EscapeDataString(L["wa_more"].Value)`; у кнопки заказа до JS `href="@WHATSAPP_URL"`.

### М5. Мусор
- Убраны неиспользуемые `currentCulture`, `dir` и BOM в начале файла. У строки сводки `data-summary`, как в макете (`id` оставлен).

### Решение владельца 03.12: PayBox нужен
- `Rollup.{he,ru}.resx`, ключ `pay`: «…Bit, PayBox או העברה בנקאית» / «…Bit, PayBox или перевод». Совпадает с `_OrderNote`.

## Проверка

- `dotnet build`: 0 предупреждений, 0 ошибок.
- `node tests-rollup.js http://localhost:5080 .` — ТЗ §7 T01–T07 на he/ru × 390/1366: итог, нижняя панель, текст WhatsApp, ссылки «Вопрос?» и «больше 3», «Назад», F5, неверные значения sessionStorage. Результат: все проверки прошли.
- Скриншоты после исправлений: `he-390.png`, `he-1366.png`, `ru-390.png`, `ru-1366.png`.

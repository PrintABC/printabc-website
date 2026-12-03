# Ролл-апы (/rollup): исправления по ревью 22.11 и 02.12

Для разработчика. По каждому пункту: что было не так и что сделано. Код — в этом PR, комментарии в коде на русском.
База — PR #22 (баннеры, `claude/project-thread-rrsoja-fixes`, включает b09dbb2): в нём уже исправлены общие файлы. Здесь меняется только `Pages/Rollup.cshtml` и `Rollup.{he,ru}.resx`.
Ревью: [22.11](https://github.com/PrintABC/printabc-website/blob/claude/project-thread-gg12d9/docs/reviews/2026-11-22-rollup-review.md), [02.12](https://github.com/PrintABC/printabc-website/blob/claude/project-thread-gg12d9/docs/reviews/2026-12-02-rollup-review.md). ТЗ — `docs/rollup/tz.md` v1.0.1 (ветка PR #13).

Правила разработчика 15.11 соблюдены: JS inline в `Pages/Rollup.cshtml`, `RollupModel` пустой, цены в `data-price`, ссылка — общая `WHATSAPP_URL`.

## Уже сделано (не в этом PR)

- **Б1. Нижняя панель вела на /stickers.** Решение владельца 03.12 (вариант C): `_BottomBar` сам показывает «Рассчитать цену наклеек» только на /stickers, на остальных страницах — только WhatsApp и телефон (PR #22). Странице ролл-апов ничего задавать не нужно.
- **В5. Меню ☰**, **М2. scroll-padding**, **М3. «רול אפ»** — общие файлы в PR #22.
- **В1. Стили `ru-*` в `pages.css`**, LRM в he `meta_description`/`rollup_description`, **PayBox** — коммит разработчика b09dbb2.

## Страница

### В2. Иврит: «₪ 280» вместо «280 ₪»
- Razor: `@Money(280)` (из `Helpers.Money`, PR #22) на кнопках и в итоге.
- JS: `money(p)` — то же самое для итога, панели и текста WhatsApp.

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

## Проверка

- `dotnet build`: 0 предупреждений, 0 ошибок.
- `node tests-rollup.js http://localhost:5080 .` — ТЗ §7 T01–T07 на he/ru × 390/1366: итог, текст WhatsApp, ссылки «Вопрос?» и «больше 3», «Назад», F5, неверные значения sessionStorage. Результат: все проверки прошли.
- Скриншоты после исправлений: `he-390.png`, `he-1366.png`, `ru-390.png`, `ru-1366.png`.

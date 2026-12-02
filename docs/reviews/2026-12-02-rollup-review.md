# Ревью «Ролл-апы» (/rollup), 2026-12-02, второй проход

Продукт: сайт PrintABC, страница «Ролл-апы» / «רול אפ».
Диапазон: **f3c313f..18263ad** (14 коммитов). По ролл-апам — a332f92 «add missing styles for rollup page» (16 строк в `wwwroot/css/base.css`) и строка `<partial name="_OrderNote" />` в `Pages/Rollup.cshtml:58` (пришла с 48f184a, PR 18). Остальное — общие файлы и другие страницы: баннеры, «Доступность», «Условия», «Конфиденциальность», карта на главной, формула наклеек.
**Следующее ревью от: 18263ad.**
Агент: судья Opus, один, без агентов-помощников. Режим только чтения: в репозиторий, на GitHub, в ТЗ и STATE ничего не писал.
Эталоны: ТЗ v1.0.1 (`docs/rollup/tz.md`), макет `design/mockup/{he,ru}/rollup.html`, `rollup.js`, `pages.css` (блок `Roll-up stands`), `CLAUDE.md` репозитория дизайна, прошлое ревью `2026-11-22-rollup-review.md`.
Где проверяли:
- Тест-сайт Cloud Run `https://printabc-site-118871514697.me-west1.run.app/rollup` и `/ru/rollup`. На нём код **18263ad** [проверено]. HTML he и ru совпадает с локальной сборкой 18263ad (`localhost:5080`), если убрать CRLF, хэши в именах файлов и `b-*`. `tokens/base/components/layout/pages.css` и `main.js` совпадают побайтно с `wwwroot` из 18263ad.
- Локально: `dotnet build --no-incremental -o <scratch>` — **0 Warning(s), 0 Error(s)** [проверено].
- Playwright (Chromium): he/ru × 390 и 1366 — T01–T07, клавиатура, замеры; макет `file://…/design/mockup/{he,ru}/rollup.html` для сравнения.

Скриншоты: `2026-12-02-rollup-img/` (все файлы `j-*` — судья).
Не ошибки (решения 15.11): цена в браузере из `data-price`, inline JS, пустой `RollupModel`, `api.whatsapp.com/send/?phone=…&text=`, нет сервера, нет строки НДС, самовывоз, нет оплаты на сайте.

**Открыто: Б — 1 (Б1), В — 5 (В1 частично, В2–В5), М — 6 (М1–М5, новое М6).** Закрыто полностью: ничего. Частично: В1.

## 1. Коротко

- Готовность около **70 %** [оценка]. 22.11 было 65 %. Прибавка — только за В1: на телефоне «Ваш заказ» теперь стоит сразу под количеством, кнопки идут в ряд по три, фото 220/380 px, как в макете.
- **В1 закрыт частично.** Блок `ru-*` положили в `base.css`, а не в `pages.css`. `base.css` подключается раньше `components.css`, и правило `.pill` перебивает `.ru-qty`. Поэтому кнопки количества — овалы (`border-radius: 999px`, `min-height: 44px`, `padding: 0 16px`, текст по центру), а в макете — прямоугольники 12 px. На иврите «ליחידה» вылезает за рамку. Исправление — перенести 16 строк в конец `pages.css`. Судья проверил его вставкой на live: получились размеры макета 111×109 (he) и 111×132 (ru), радиус 12 px.
- **Б1 открыт** (четвёртый раз подряд): нижняя панель на 390 he/ru — «חשבו מחיר למדבקות» / «Рассчитать цену наклеек» → `/stickers`, итога нет. `_BottomBar.cshtml` в диапазоне не трогали.
- Остальные пункты не трогали: «₪ 280» без LRM (В2), `%0a` и разрыв перед 📎 (В3), T04 и T07 падают — нет `sessionStorage` (В4), в меню ☰ нет «Ролл-апов» (В5), «Вопрос?» → `wa.me` (М1), `scroll-padding-bottom: 16px` (М2), «רול-אפים» (М3), М4 и М5.
- Новое — М6, общее: блок `_OrderNote` пишет «Bit, PayBox», а «Получение и оплата» страницы — без PayBox. Это то же, что М4 «Конвертов» 02.12, вопрос владельцу один.
- Коммиты диапазона ролл-апы не сломали [проверено]. Из `pages.css` ни одно правило не удалено, только добавлены новые. Плитка на главной и ссылка в футере ведут на `/rollup` и `/ru/rollup`. Консоль чистая, горизонтальной прокрутки нет.

## 2. Что работает [проверено]

- Сборка 18263ad: 0 предупреждений, 0 ошибок.
- Цены: `data-price` 280/540/750, «за шт.» 280/270/250, по умолчанию 1 шт. T01 = 280, T02 = 540, T03 = 750 на he и ru, 390 и 1366. Та же цена стоит в раскодированном тексте WhatsApp: «מחיר: 750 ₪ כולל מע״מ» / «Цена: 750 ₪ с НДС».
- T05 (`"7"`), T06 (`"abc"` и `""`) → 280 на всех четырёх прогонах. Проходят потому, что значение вообще не читается (см. В4).
- Клавиатура: фокус на «1 шт.», стрелка (he ←, ru →) → выбрано «2 шт.», итог 540 ₪ (4/4).
- Ссылка «больше 3» после раскодирования совпадает с §5.2 на he и ru, цены и количества в ней нет.
- Сводка: he «1 רול אפ ⁦85×200⁩ ס״מ», ru «Ролл-ап 85 × 200 см · 2 шт.». Иврит «85×200» в LRI/PDI.
- Телефон 390, порядок блоков (он исправлен, это часть В1): фото 358×220; кнопки в ряд по 111 px (y = 548); «больше 3» y = 697/720; «Ваш заказ» y = 769 (he) / 792 (ru); «Что входит» y = 1432/1590. На 1366 фото 703×380, как в макете. В макете на he 390 у «Что входит» тоже x = 106 и ширина 268, это не ошибка.
- Консоль без ошибок и предупреждений (4/4). Горизонтальной прокрутки нет (4/4).
- Блок условий `_OrderNote` на he и ru выводится переведённым (3a8f1dd починил путь к resx), ссылки ведут на `/terms#tos-3` и `/privacy`. В меню ☰ появилась ссылка `/accessibility`.

## 3. Статус находок

### Прошлые (22.11)

| ID | Ур. | Что | Статус | Доказательство (18263ad / live) |
|---|---|---|---|---|
| Б1 | Б | Нижняя панель → /stickers, итога нет | **открыто** | `Shared/_BottomBar.cshtml:2` `href="/stickers"` (файл в диапазоне не менялся). Live 390: he «חשבו מחיר למדבקות» → `/stickers`, ru → `/ru/stickers`, после «3 шт.» не меняется. `j-he-390-qty3-bar.png`, `j-ru-390-qty3-bar.png` |
| В1 | В | Стили `ru-*` не перенесены | **частично** | Порядок на телефоне, сетка 3 в ряд и высота фото — закрыто (a332f92). Форма кнопок — нет: блок лежит в `base.css:192-206`, его перебивает `.pill` из `components.css:92-105`. Computed: `border-radius 999px`, `min-height 44px`, `padding 0 16px` (выбранная — `11px 13px`), `align-items center`. В макете 12px / 96px / 12px 14px / flex-start. `j-he-390-qty-vs-mockup.png`, `j-ru-390-qty-vs-mockup.png` |
| В2 | В | Иврит «₪ 280» без LRM | **открыто** | `Rollup.cshtml:26,30,34,53,151`, `Rollup.he.resx` не менялся. Live he 390, итог: цифры x = 106–161, ₪ x = 57 (знак слева). В макете цифры 57–112, ₪ 148. В WhatsApp «מחיר: 750 ₪» без U+200E |
| В3 | В | WhatsApp на `%0a`, разрыв перед 📎 | **открыто** | `Rollup.he.resx:225-231`, `Rollup.cshtml:99,146`. Live `href`: «…דרך %0a📎 ←…», в раскодированном тексте «את קובץ ההדפסה אשלח מיד דרך \n📎». ru: «…через \n📎 →…». Ключей `wa_*` нет (0) |
| В4 | В | Нет sessionStorage (T04, T07) | **открыто** | В `Rollup.cshtml:97-158` нет `sessionStorage` и `pageshow`. T04 (3 → главная → «Назад») = 280, T07 (2 → F5) = 280 на 4/4. `sessionStorage` = `{}` |
| В5 | В | Нет «Ролл-апов» в меню ☰ | **открыто** | `_Header.cshtml:53-62`. Live: `/stickers, /business-cards, /catalogs, /#products, /#how, /#reviews, /#contact, /accessibility`. Единственная правка меню — ссылка `/accessibility` (4da3f1e). `j-ru-390-menu.png`, `j-he-390-menu.png`. В футере `_Footer.cshtml:15` по-прежнему `href="#"` у `branding` |
| М1 | М | «Вопрос?» → `wa.me` | **открыто** | `Rollup.cshtml:59` (раньше :58). Live he/ru `https://wa.me/972508494172` |
| М2 | М | `scroll-padding-bottom: 16px` | **открыто** | `wwwroot/css/base.css:15`, live 390 computed `16px`. a332f92 дописал в конец `base.css`, а эту строку не тронул |
| М3 | М | Иврит «רול-אפים» в крошке и футере | **открыто** | `_Breadcrumbs.he.resx:151`, `_Footer.he.resx:181`. Live he: крошка «רול-אפים», футер «רול-אפים» |
| М4 | М | «Больше 3» без кодирования; `href="#"` у кнопки заказа | **открыто** | `Rollup.cshtml:38`, `:57` |
| М5 | М | `currentCulture`/`dir` не используются, BOM, нет `data-summary` | **открыто** | `Rollup.cshtml:8,10`, байты `ef bb bf` в начале файла, `data-summary` — 0 вхождений |

### Новые в диапазоне

| ID | Ур. | Что | Где | ТЗ |
|---|---|---|---|---|
| М6 | М | `_OrderNote`: «Bit, PayBox» расходится с `pay` страницы «Bit или перевод» | `Resources/Pages/Shared/_OrderNote.{he,ru}.resx:124`, `Rollup.{he,ru}.resx:207-208` | §8 `pay` |

Отдельной новой ошибкой судья не считает то, что блок `ru-*` лежит в `base.css`: это причина «частично» у В1, см. §4.

### Тесты ТЗ §7 [проверено, Playwright, live = 18263ad]

| Тест | he 390 | he 1366 | ru 390 | ru 1366 | Ожидание |
|---|---|---|---|---|---|
| T01 открыть | 280 ✓ | 280 ✓ | 280 ✓ | 280 ✓ | 280 |
| T02 «2 шт.» | 540 ✓ | 540 ✓ | 540 ✓ | 540 ✓ | 540 |
| T03 «3 шт.» | 750 ✓ | 750 ✓ | 750 ✓ | 750 ✓ | 750 |
| T04 3 → другая → «Назад» | 280 ✗ | 280 ✗ | 280 ✗ | 280 ✗ | 750 |
| T05 `"7"` → F5 | 280 ✓ | 280 ✓ | 280 ✓ | 280 ✓ | 280 |
| T06 `"abc"` / `""` → F5 | 280 ✓ | 280 ✓ | 280 ✓ | 280 ✓ | 280 |
| T07 2 → F5 | 280 ✗ | 280 ✗ | 280 ✗ | 280 ✗ | 540 |
| Нижняя панель (390) | ✗ «חשבו מחיר למדבקות» → /stickers, итога нет | скрыта (норма) | ✗ «Рассчитать цену наклеек» → /ru/stickers | скрыта (норма) | «סה״כ ‎N ₪‎ / להזמנה ←», «Итого N ₪ / Заказать →», ссылка = заказ |
| Цена в WhatsApp = итог | ✓ (без LRM ✗) | ✓ (без LRM ✗) | ✓ | ✓ | §5.1 |
| Текст WhatsApp = §5.1 | ✗ разрыв перед 📎 | ✗ | ✗ разрыв перед 📎 | ✗ | одна строка |

Раскодированный текст кнопки заказа на T03:
```text
he: שלום! אני רוצה להזמין רול אפ.
    גודל: ⁦85×200⁩ ס״מ
    ערכה: מתקן + הדפסה + תיק נשיאה
    כמות: 3 יח׳
    מחיר: 750 ₪ כולל מע״מ            ← нет LRM (В2)
    את קובץ ההדפסה אשלח מיד דרך ␠
    📎 ← "מסמך" (לא "גלריה").         ← лишний перевод строки (В3)
ru: Здравствуйте! Хочу заказать ролл-ап.
    Размер: 85 × 200 см
    Комплект: стенд + полотно + сумка
    Количество: 3 шт.
    Цена: 750 ₪ с НДС
    Файл для печати пришлю следом через ␠
    📎 → «Документ» (не «Галерея»).   ← лишний перевод строки (В3)
```

## 4. Подробно и код (открытые)

Код из ревью 22.11 §4 по-прежнему подходит. Ниже он повторён в сжатом виде, номера строк — по 18263ad. После :57 номера сдвинулись на +1 из-за `_OrderNote`.

### Б1. Нижняя панель телефона → /stickers [проверено: код + live 390 he/ru]

Ни `_BottomBar.cshtml`, ни `_Layout.cshtml`, ни `Utils/` в диапазоне не менялись. `_Layout.cshtml:32` передаёт `model="@ViewData["BottomBar"]"`, но партиал модель не читает, а Rollup её не задаёт. Уровень — Б, как раньше: главная кнопка телефона ведёт на другой продукт, §7 прямо это проверяет. Это четвёртый повтор (конверты 17.11, мероприятия 20.11, ролл-апы 22.11, сейчас).
```csharp
// Utils/Helpers.cs, namespace PrintABC.Utils
public record BottomBarModel(string Label, string Arrow);
```
```cshtml
@* Pages/Shared/_BottomBar.cshtml — заменить строку 2 (строка 1, wa-float, остаётся) *@
@{ var bar = ViewData["BottomBar"] as PrintABC.Utils.BottomBarModel; }
<div class="bottom-bar">
@if (bar is not null)
{
    <div class="bottom-bar__price"><span class="bottom-bar__label">@L["total"]</span>
      <output class="bottom-bar__total" data-bar-total aria-live="polite">— ₪</output></div>
    <a class="btn btn--primary" data-bar-ok href="@WHATSAPP_URL" target="_blank" rel="noopener noreferrer">@bar.Label <span aria-hidden="true">@bar.Arrow</span></a>
}
else
{
    @* как сейчас: /stickers + иконки WhatsApp и телефона *@
}
</div>
```
```cshtml
@* Pages/Rollup.cshtml, блок @{ } вверху *@
ViewData["BottomBar"] = new BottomBarModel(L["bar_order"].Value, isRtl ? "←" : "→");
```
Ключи: `total` («סה״כ» / «Итого») — в `_BottomBar.{he,ru}.resx`; `bar_order` («להזמנה» / «Заказать») — в `Rollup.{he,ru}.resx`. Итог и ссылку панели обновляет скрипт В3 (`barTotal`, `barOk`).

### В1 (частично). Кнопки количества — овалы вместо прямоугольников [проверено: computed style live + макет + вставка исправления]

- Что сделано в a332f92: блок из макета перенесён дословно (без строки комментария). Но перенесён в конец `wwwroot/css/base.css:192-206`, а не в `pages.css`, как в макете (`design/mockup/assets/css/pages.css`, блок `Roll-up stands`). CLAUDE.md §1.1 требует копировать CSS из макета в те же файлы и сохранять порядок подключения `tokens → base → components → layout → pages`. Коммит 13ab4e1 «change incorrect style placement in wrong files» перенёс из `base.css` в `pages.css` стили баннеров, а блок ролл-апов оставил на месте.
- Что из этого выходит: у `.ru-qty` и `.pill` одинаковая специфичность (0,1,0). `components.css` подключается после `base.css`, поэтому побеждает `.pill`:

| Свойство `.ru-qty` | Макет | Live 18263ad |
|---|---|---|
| `border-radius` | 12px | 999px (овал) |
| `min-height` | 96px | 44px |
| `padding` | 12px 14px (выбранная 11px 13px) | 0 16px (выбранная 11px 13px) |
| `align-items` | flex-start | center |
| Размер на 390, he / ru | 111×109 / 111×132 | 111×121 / 111×144 |
| На 1366 | 226×109 | 226×121 |

  У невыбранных кнопок «250 ₪ ליחידה» переносится и упирается в скругление: «ליחידה» выходит за рамку (`j-he-390-qty-vs-mockup.png`). При выборе отступ меняется с `0 16px` на `11px 13px`, и содержимое сдвигается.
- Что уже работает: `.ru-qtys .opt-list` (0,2,0), `#ru-calc …` и `.ru-hero` никто не перебивает. Сетка 3 в ряд, фото 220/380 и порядок блоков на телефоне совпадают с макетом.
- Уровень: **В**, как и было. Это главный элемент выбора на странице, и вид не совпадает с макетом на всех ширинах. Цена и итог при этом верные.
- Как исправить: удалить `base.css:191-206` (пустую строку и блок) и вставить блок в конец `wwwroot/css/pages.css` дословно из макета:
```css
/* ---- Roll-up stands ---- */
.ru-hero { width: 100%; height: clamp(220px, 28vw, 380px); object-fit: cover; border-radius: 14px; }
.ru-qtys .opt-list { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 12px; }
.ru-qty { flex-direction: column; align-items: flex-start; justify-content: center; gap: 2px; min-height: 96px; padding: 12px 14px; border-radius: var(--r-md); }
.pill.ru-qty:has(input:checked) { padding: 11px 13px; }
.ru-qty__name { font-weight: 700; }
.ru-qty__total { font-size: 1.25rem; font-weight: 800; }
.ru-qty__unit { font-size: 15px; color: var(--c-muted); font-weight: 400; }
/* phone: order panel right under the quantity choice, "What's included" after it (as in the design) */
@media (max-width: 767.98px) {
  #ru-calc .product-layout__main { display: contents; }
  #ru-calc .summary-panel { order: 1; flex-basis: 100%; }
  #ru-calc .ru-incl { order: 2; }
  #ru-calc .ru-hero, #ru-calc .ru-qtys, #ru-calc .ru-more { flex-basis: 100%; }
}
```
  Проверено вставкой этих правил после всех стилей на live 390: he 111×109, ru 111×132, `radius 12px`, `min-height 96px`, `padding 12px 14px`, `flex-start` — то же, что в макете. «Ваш заказ» y = 757/780 остаётся под количеством. Скриншоты `j-he-390-qty-cssfix.png`, `j-ru-390-qty-cssfix.png`.

### В2. Иврит: цена без LRM [проверено: координаты символов live и макета]

Затронуты `Rollup.cshtml:26,30,34` (кнопки), `:53` (начальный итог), `:151` (JS, `"" + sel.price + " ₪"`), `Rollup.he.resx:123` (`meta_description`), `:129` (подзаголовок), `:225-231` (WhatsApp). Live he 390: ₪ стоит левее цифр. В макете `money()` из `rollup.js` ставит ₪ правее. Уровень В (§7: «540 ₪, не ₪ 540»).
```csharp
// Utils/Helpers.cs, класс Helpers
public static string Money(int p) =>
    CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? $"‎{p} ₪‎" : $"{p} ₪";
```
```cshtml
@* Rollup.cshtml:26 (так же :30 — 540/270, :34 — 750/250) *@
<span class="ru-qty__name">1 @L["units"]</span><span class="ru-qty__total">@Money(280)</span><span class="ru-qty__unit">@Money(280) @L["qty_unit"]</span>
@* :53 *@
<output class="price-box__total" id="ru-total" aria-live="polite">@Money(280)</output>
```
В `Rollup.he.resx` вставить строки `subtitle` и `meta_description` из §8 дословно, с `&#x200E;` вокруг «250 ₪» и «280 ₪». JS-часть — `money()` в скрипте В3.

### В3 + В4. Текст WhatsApp и sessionStorage [проверено: resx, код, раскодированный href, T04/T07]

`Rollup.{he,ru}.resx:225`: в `whatsapp_template` стоят `%0a` и `%2B`, а `Rollup.cshtml:146` склеивает строку без `encodeURIComponent`. В `:97-158` нет `sessionStorage` и `pageshow`. Как исправить: в обоих resx удалить `whatsapp_template` и добавить `wa_hello, wa_size, wa_kit, wa_qty, wa_price, wa_file` дословно из §8 (в he — с LRI/PDI и LRM), в `summary_line` заменить `{qty}` на `{n}`. `Rollup.cshtml:97-158` заменить таким кодом:
```cshtml
@section Scripts {
<script>
(() => {
    const t = {
        summary: @Json.Serialize(L["summary_line"].Value),
        hello: @Json.Serialize(L["wa_hello"].Value), size: @Json.Serialize(L["wa_size"].Value),
        kit: @Json.Serialize(L["wa_kit"].Value),     qty:  @Json.Serialize(L["wa_qty"].Value),
        price: @Json.Serialize(L["wa_price"].Value), file: @Json.Serialize(L["wa_file"].Value),
    };
    const whatsappUrl = @Json.Serialize(WHATSAPP_URL);
    const KEY = "printabc-rollup", DEF = "1";                        // ТЗ §3
    const isRtl = document.documentElement.dir === "rtl";
    const money = p => isRtl ? "‎" + p + " ₪‎" : p + " ₪"; // ТЗ §8
    const fill = (s, n, price) => s.replaceAll("{n}", n).replaceAll("{price}", price);
    const root = document.getElementById("ru-calc");
    const radios = root.querySelectorAll('input[name="qty"]');
    const sumText = document.getElementById("ru-sum-text"), total = document.getElementById("ru-total");
    const next = document.getElementById("ru-next");
    const barTotal = document.querySelector("[data-bar-total]"), barOk = document.querySelector("[data-bar-ok]"); // Б1
    function render(q) {
        const r = [...radios].find(x => x.value === q) || radios[0];
        r.checked = true;
        const n = r.value, price = money(Number(r.dataset.price));
        sumText.textContent = fill(t.summary, n, price);
        total.textContent = price;
        const msg = [t.hello, t.size, t.kit, fill(t.qty, n, price), fill(t.price, n, price), t.file].join("\n");
        next.href = whatsappUrl + encodeURIComponent(msg);
        if (barTotal) barTotal.textContent = price;
        if (barOk) barOk.href = next.href;
        try { sessionStorage.setItem(KEY, n); } catch (e) { }
    }
    function restore() {
        let s = null;
        try { s = sessionStorage.getItem(KEY); } catch (e) { }
        render(s === "1" || s === "2" || s === "3" ? s : DEF);        // иное → 1 шт.
    }
    root.addEventListener("change", e => { if (e.target.name === "qty") render(e.target.value); });
    window.addEventListener("pageshow", e => { if (e.persisted) restore(); });
    restore();
})();
</script>
}
```
Уровень В у обоих, как 22.11. Цена в тексте верная, но текст разорван (В3), а «Назад» и F5 сбрасывают выбор (В4; T04 и T07 — 0/4).

### В5. Меню ☰ [проверено: код + live 390]

`_Header.cshtml:54-56`: строки stickers, business-cards и catalogs остались, новых пунктов нет. Правка общая на четыре страницы:
```cshtml
@* _Header.cshtml, блок @{ } вверху *@
var page = (Context.Request.Path.Value ?? "/").ToLowerInvariant();
if (page == "/ru" || page.StartsWith("/ru/")) page = page.Substring(3);
string? Cur(string href) => page == href ? "page" : null;

@* _Header.cshtml:54-56 заменить: *@
<a href="/stickers" aria-current="@Cur("/stickers")">@L["stickers"]</a>
<a href="/business-cards" aria-current="@Cur("/business-cards")">@L["business_cards"]</a>
<a href="/catalogs" aria-current="@Cur("/catalogs")">@L["catalogs"]</a>
<a href="/pinkasim" aria-current="@Cur("/pinkasim")">@L["pinkasim"]</a>
<a href="/envelopes" aria-current="@Cur("/envelopes")">@L["envelopes"]</a>
<a href="/events" aria-current="@Cur("/events")">@L["events"]</a>
<a href="/rollup" aria-current="@Cur("/rollup")">@L["rollups"]</a>
```
Ключи в `_Header.{he,ru}.resx`: `pinkasim` «פנקסים» / «Бухгалтерские книжки», `envelopes` «מעטפות» / «Конверты», `events` «הדפסה לאירועים» / «Печать для мероприятий», `rollups` «רול אפ» / «Ролл-апы». В футере `_Footer.cshtml:15`: `<a href="#">@L["branding"]</a>` → `<a href="/events">@L["events"]</a>`.

### М — мелочи

- **М1.** `Rollup.cshtml:59`: `href="https://wa.me/@(PHONE_NUMBER)"` → `href="@WHATSAPP_URL" target="_blank" rel="noopener noreferrer"`.
- **М2.** `wwwroot/css/base.css`, после правила `html` (строки 10–16): `@media (max-width: 767px) { html { scroll-padding-bottom: calc(var(--bar-h) + 16px); } }`.
- **М3.** `_Breadcrumbs.he.resx:151` и `_Footer.he.resx:181`: «רול-אפים» → «רול אפ» (§8 `title`, макет `he/rollup.html`).
- **М4.** `Rollup.cshtml:38`: `href="@(WHATSAPP_URL + Uri.EscapeDataString(L["wa_more"].Value))"`. `:57`: `href="#"` → `href="@WHATSAPP_URL"`.
- **М5.** `Rollup.cshtml:8,10`: удалить `currentCulture` и `dir` (`isRtl` оставить для Б1). Сохранить файл без BOM. В `:52` добавить `data-summary` к `<p class="cat-summary">`, как в макете.
- **М6 (новое).** `_OrderNote` (48f184a) под кнопкой заказа: «תשלום בעת האיסוף: מזומן, אשראי, Bit, **PayBox** או העברה בנקאית» / «наличные, карта, Bit, **PayBox**, перевод». Блок страницы «Получение и оплата» (`Rollup.{he,ru}.resx:207-208`, §8 `pay`) — «Bit или перевод», без PayBox. Клиент видит на одной странице два разных списка. Текст общий для всех страниц, это не ошибка ролл-апов. Нужно решение владельца, тот же вопрос, что М4 «Конвертов» 02.12. Если PayBox принимают — поправить `pay` в ТЗ §8 и resx, если нет — убрать PayBox из `_OrderNote`. [проверено: live he/ru]

### Правки общих файлов (закрывают несколько страниц сразу)

| Файл | Что | Закрывает здесь |
|---|---|---|
| `Utils/Helpers.cs` + `_BottomBar.cshtml` + `_BottomBar.{he,ru}.resx` | `BottomBarModel`, панель с итогом | Б1 (и Б1 конвертов/мероприятий) |
| `Utils/Helpers.cs` | `Money(int)` с LRM | Razor-часть В2 |
| `_Header.cshtml` + resx, `_Footer.cshtml` | 4 пункта меню, `/events` в футере | В5 |
| `wwwroot/css/base.css` | `scroll-padding-bottom` на ≤767 | М2 |
| `_Breadcrumbs.he.resx`, `_Footer.he.resx` | «רול אפ» | М3 |
| `_OrderNote.{he,ru}.resx` или ТЗ `pay` | после решения владельца | М6 |

Порядок: В1 (перенос 16 строк, 5 минут) → Б1 → скрипт В3/В4 → В2 → В5 → М.

## 5. Сняты судьёй

- **`_OrderNote` вне ТЗ ролл-апов.** Блок добавлен по решению об обязательной информации (PR 18, 48f184a), на всех страницах заказа одинаково. Ошибкой ролл-апов не считается, расхождение по PayBox вынесено в М6.
- **«Что входит» на he 390 уже экрана (x = 106, ширина 268)**: в макете те же 106 и 268 (замер судьи), это ширина по содержимому.
- **Нижняя панель в полностраничных скриншотах стоит посреди страницы** (`j-*-390-full.png`): так Playwright снимает `position: fixed` при полностраничном снимке, на странице этого нет. Реальное положение — `j-*-390-qty3-bar.png`.
- **Массовая переформатировка `pages.css` (±1469 строк)**: правила сравнены по селекторам и свойствам. Удалённых 0, добавлено 60 — баннеры, `order-note`, `cancel-card`, страницы условий. Правил `ru-*` и общих `.pill`, `.summary-panel`, `.product-layout*` правка не изменила.
- **Карта на главной, Waze, формула наклеек, страницы /terms, /privacy, /accessibility, /banners** — вне /rollup. На ролл-апы влияют только ссылки футера и меню на `/terms`, `/privacy`, `/accessibility`, и они рабочие.

Вопрос владельцу один — М6 (PayBox), общий с «Конвертами». Действий владельца для проверки не потребовалось.

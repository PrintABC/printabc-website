# Перенос нового сайта на printabc.co.il — план (15.12.2026)

## Что сейчас (проверено 15.12)
- DNS домена: ns1/ns2.edomain.co.il (панель регистратора edomain).
- printabc.co.il и www → A 20.86.110.57 = старый сайт, Azure App Service (TXT printsite20171206022433.azurewebsites.net), ASP.NET MVC 5 / IIS. http→https 301 работает.
- Почта: Google Workspace (MX aspmx.l.google.com + alt1–4). SPF: include:_spf.google.com + ip4 104.37.191.176 и .180 (кто отправляет с этих IP — неизвестно). DMARC нет. TXT MS=… (проверка Microsoft) и google-site-verification — не трогать.
- Старый сайт: robots.txt и sitemap.xml нет (404). URL: /Category/{BusinessCards,Cards,Envelopes,Pinkasim,Stickers,WeddingCards}, /Home/{About,Contact,Terms}, /RU и /ru/… (те же пути).
- Новый сайт: Cloud Run me-west1. Domain mappings в me-west1 НЕ поддерживается (офиц. список регионов, 10 шт., me-west1 нет).

## Как подключить домен к Cloud Run (выбор Andriy)
A. Firebase Hosting → rewrite на Cloud Run me-west1: бесплатный SSL, домен, ≈0 ₪ на нашем трафике. ✅ ВЫБРАНО Andriy 15.12.
B. Google Load Balancer: ≈ $18/мес + трафик, самый «правильный».
C. Перенести сервис в europe-west1 и Domain mapping (Preview): бесплатно, но сервер не в Израиле.

## Шаги
1. Бэкап старого сайта: в Azure (чей аккаунт?) — Download publish profile / App Service backup; сохранить копию кода и скриншоты. Старый App Service НЕ удалять минимум 30 дней (откат).
2. Скриншот всех DNS-записей в edomain до изменений.
3. Редиректы 301 (разработчик, Program.cs): /Category/Stickers→/stickers, /Category/BusinessCards→/business-cards, /Category/Envelopes→/envelopes, /Category/Pinkasim→/pinkasim, /Category/Cards и /Category/WeddingCards→/events, /Home/About→/about, /Home/Terms→/terms, /Home/Contact→/ (или страница контактов), /RU и /ru/…→/ru/… аналогично. Без учёта регистра.
4. Боевой домен: убрать noindex (только *.run.app закрыт), canonical/hreflang/sitemap на https://printabc.co.il. Решить основной: printabc.co.il или www (второй → 301).
5. Firebase → Hosting → Add custom domain для printabc.co.il и www. Выбрать «Advanced/Quick setup» с предварительной проверкой: сначала добавить в edomain только TXT (подтверждение владения) и запись ACME-challenge, дождаться выпуска SSL, и только потом менять A. Так сайт не останется без HTTPS на время выпуска сертификата (до 24 ч).
5a. До переключения проверить на https://printabc-website.web.app: страницы, калькуляторы наклеек и каталогов (POST), заголовок X-Robots-Tag есть, редиректы 301.
6. Заранее снизить TTL A-записей до 300 с (за сутки).
7. Переключение: в edomain заменить A для @ и www на адреса, которые даст Firebase. TXT Firebase ДОБАВИТЬ рядом с существующими (не заменять). MX, SPF, MS=, google-site-verification — не трогать.
8. Проверка после: SSL, обе версии адреса, старые URL дают 301, письмо туда/обратно, Google Search Console (новый sitemap).
9. Откат: вернуть A 20.86.110.57 для @ и www (при TTL 300 — минуты).

## Важно про Firebase (найдено при пересмотре 15.12)
- Firebase передаёт в Cloud Run только cookie с именем `__session`, остальные вырезает. Калькуляторы наклеек и каталогов делают POST с защитой antiforgery (нужен cookie) → без исправления давали бы ошибку 400. Исправлено в PR #45: cookie antiforgery переименован в `__session`, проверено локально (с cookie 200, без — 400).
- Если в политике конфиденциальности указано имя cookie `.AspNetCore.Antiforgery` — заменить на `__session`.

## Неизвестно — спросить Andriy
- Доступ к edomain.co.il (логин) — у кого?
- Старый сайт в Azure: в чьей подписке (у Andriy есть только printaspreact)?
- 104.37.191.176/180 в SPF — что это (старый сервер, сервис рассылок?).
- Есть ли Google Search Console на домене?
- Что со страницами Cards/WeddingCards/Contact на новом сайте? (в PR пока: Cards и WeddingCards → /events, Contact → главная)
- Основной адрес: printabc.co.il или www.printabc.co.il?

## SEO: чек-лист переноса (не потерять индексацию)
- [x] 1. 301 со всех старых URL одним редиректом (этот PR, `Utils/LegacyUrls.cs`).
- [ ] 2. Смена адреса в поисковиках не нужна — домен тот же (printabc.co.il).
- [ ] 3. В день переноса отправить https://printabc.co.il/sitemap.xml в Google Search Console, Bing Webmaster Tools, Yandex Webmaster (Bing и Yandex подтверждений на домене сейчас нет — подтвердить заранее TXT-записью). — Andriy
- [x] 4. На printabc.co.il нет noindex, на *.run.app / *.web.app / *.firebaseapp.com / *.azurewebsites.net есть (этот PR). После переноса проверить вживую. — разработчик
- [ ] 5. Старый сайт (Azure) не удалять 30 дней — откат. — Andriy
- [ ] 6. Обновить ссылки со старыми /Category/… в Google Business Profile (Карты), Facebook, Instagram, Zap. — Andriy
- [ ] 7. 2–4 недели после переноса: раз в неделю отчёт «Страницы» в Search Console — нет ли 404 со старых адресов; найденные добавить в LegacyUrls. — Andriy / разработчик

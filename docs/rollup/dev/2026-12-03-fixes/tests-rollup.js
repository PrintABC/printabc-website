// Проверка ролл-апов (ТЗ §7 T01–T07) на he/ru × 390/1366. Запуск: node tests-rollup.js [base-url] [папка-скриншотов]
const { chromium } = require('playwright');
const BASE = process.argv[2] || 'http://localhost:5080';
const OUT = process.argv[3] || '.';
const EXP = { 1: 280, 2: 540, 3: 750 };
(async () => {
  const b = await chromium.launch(); let fail = 0;
  const ok = (c, m) => { if (!c) { fail++; console.log('FAIL', m); } };
  for (const lang of ['he', 'ru']) for (const w of [390, 1366]) {
    const ctx = await b.newContext({ viewport: { width: w, height: 900 } }); const p = await ctx.newPage();
    const errs = []; p.on('pageerror', e => errs.push(e.message));
    const url = BASE + (lang === 'ru' ? '/ru' : '') + '/rollup';
    const LRM = lang === 'he' ? '‎' : '';
    const state = () => p.evaluate(() => ({
      q: document.querySelector('#ru-calc input[name="qty"]:checked').value,
      total: document.getElementById('ru-total').textContent,
      bar: (document.querySelector('[data-bar-total]') || {}).textContent,
      barHref: (document.querySelector('[data-bar-ok]') || {}).href,
      wa: document.getElementById('ru-next').href,
      ask: [...document.querySelectorAll('.calc__ask')].map(a => a.href)
    }));
    const check = async (tag, n) => {
      const s = await state(); const money = LRM + EXP[n] + ' ₪' + LRM;
      ok(s.q === String(n), `${lang} ${w} ${tag}: q=${s.q}, ждали ${n}`);
      ok(s.total === money, `${lang} ${w} ${tag}: итог ${JSON.stringify(s.total)}`);
      ok(s.bar === money, `${lang} ${w} ${tag}: панель ${JSON.stringify(s.bar)}`);
      ok(s.barHref === s.wa, `${lang} ${w} ${tag}: ссылка панели ≠ кнопке`);
      const msg = decodeURIComponent(s.wa.split('text=')[1]);
      ok(msg.includes(money) && msg.split('\n').length === 6, `${lang} ${w} ${tag}: текст WhatsApp\n${msg}`);
      ok(s.ask.every(h => h.startsWith('https://api.whatsapp.com/send/?phone=972508494172')), `${lang} ${w} ${tag}: ссылки «Вопрос/больше 3» не api.whatsapp.com`);
    };
    await p.goto(url); await check('T01', 1);
    await p.click('label.ru-qty:nth-child(2)'); await check('T02', 2);
    await p.click('label.ru-qty:nth-child(3)'); await check('T03', 3);
    await p.screenshot({ path: `${OUT}/${lang}-${w}.png`, fullPage: true });
    await p.goto(BASE + '/'); await p.goBack(); await p.waitForTimeout(300); await check('T04', 3);
    for (const v of ['7', 'abc', '']) { await p.evaluate(v => sessionStorage.setItem('printabc-rollup', v), v); await p.reload(); await check('T05/06 ' + JSON.stringify(v), 1); }
    await p.click('label.ru-qty:nth-child(2)'); await p.reload(); await check('T07', 2);
    ok(errs.length === 0, `${lang} ${w}: ошибки JS ${errs}`);
    await ctx.close();
  }
  await b.close(); console.log(fail ? `FAIL: ${fail}` : 'OK: все проверки прошли'); process.exit(fail ? 1 : 0);
})();

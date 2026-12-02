const {chromium}=require('playwright');
const BASE='http://localhost:5211/';
const cases=[['T01',null,null,'e','1',165,165],['T02','100','70','n','1',130,130],['T03','100','100','e','1',165,165],['T04','100','200','e','1',319,319],
['T05','100','200','n','1',260,260],['T06','100','250','e','1',395,395],['T07','250','100','e','1',395,395],['T08','80','130','e','1',171,171],
['T09','50','250','n','1',162,162],['T10','50','50','e','1',165,165],['T11','100','200','e','2',319,638],['T12','100','200','e','10',319,3190],
['T13','49','100','e','1','err_min'],['T14','120','120','e','1','err_max'],['T15','100','260','e','1','err_max'],['T16','100','70','e','11','err_qty'],
['T17a','','70','e','1','err_int'],['T17a2','70.5','70','e','1','err_int'],['T17b','0','70','e','1','err_min'],['T17c','100','70','e','','err_int'],['T17c2','100','70','e','1.5','err_int'],
['T17d','100','70','e','0','err_qty'],['T17e','49','300','e','1','err_min'],['T20','100','250','n','1',325,325]];
(async()=>{const b=await chromium.launch();let fail=0;const log=[];
for(const lang of ['he','ru']){
 const url=BASE+(lang=='ru'?'ru/':'')+'banners';
 const ctx=await b.newContext({viewport:{width:390,height:900}});const p=await ctx.newPage();
 const errs=[];p.on('pageerror',e=>errs.push(e.message));p.on('console',m=>{if(m.type()=='error')errs.push(m.text())});
 await p.goto(url);
 for(const [id,w,h,f,q,u,tot] of cases){
  await p.evaluate(()=>sessionStorage.clear());await p.goto(url);
  if(w!==null){await p.fill('#bn-w',w);await p.fill('#bn-h',h);await p.click(`label:has(input[name=fin][value=${f}])`);await p.fill('#bn-q',q);await p.locator('#bn-q').blur();await p.locator('#bn-w').focus();await p.locator('#bn-w').blur();}
  const r=await p.evaluate(()=>({unit:document.querySelector('#bn-unit').textContent,total:document.querySelector('#bn-total').textContent,area:document.querySelector('#bn-area').textContent,
   bar:document.querySelector('[data-bar-total]').textContent,barHref:document.querySelector('[data-bar-ok]').getAttribute('href'),next:document.querySelector('#bn-next').getAttribute('href'),
   nextDis:document.querySelector('#bn-next').getAttribute('aria-disabled'),barDis:document.querySelector('[data-bar-ok]').getAttribute('aria-disabled'),
   err:[...document.querySelectorAll('.field__error:not([hidden]) [data-err]')].map(e=>e.textContent).join('|'),big:document.querySelector('#bn-big').hidden?null:document.querySelector('#bn-big').getAttribute('href')}));
  let ok;
  const M=n=>lang=='he'?'‎'+n+' ₪‎':n+' ₪';
  if(typeof u=='number') ok=r.unit==M(u)&&r.total==M(tot)&&r.bar==M(tot)&&r.next&&r.next==r.barHref&&!r.err;
  else ok=r.total=='—'&&r.area=='—'&&r.bar=='—'&&r.next===null&&r.barHref===null&&r.nextDis=='true'&&r.barDis=='true'&&r.err.length>0&&(u!='err_max'||(r.big&&r.big.includes('%')));
  if(!ok)fail++;
  log.push(`${lang} ${id} ${ok?'OK':'FAIL'} unit=${JSON.stringify(r.unit)} total=${JSON.stringify(r.total)} bar=${JSON.stringify(r.bar)} err=${r.err}`);
  if(['T01','T02','T11'].includes(id)) log.push('  WA: '+decodeURIComponent(r.next.split('text=')[1]).replace(/\n/g,' ⏎ ')+'\n  bar==next '+(r.next==r.barHref));
  if(id=='T14') log.push('  BIG: '+decodeURIComponent(r.big.split('text=')[1]));
 }
 // T18b F5
 await p.evaluate(()=>sessionStorage.clear());await p.goto(url);await p.fill('#bn-h','200');await p.locator('#bn-h').blur();
 await p.reload();let t=await p.textContent('#bn-total');log.push(`${lang} T18b ${t.includes('319')?'OK':'FAIL'} ${t}`);if(!t.includes('319'))fail++;
 // T18 back
 await p.goto(BASE+(lang=='ru'?'ru':''));await p.goBack();await p.waitForTimeout(300);t=await p.textContent('#bn-total');log.push(`${lang} T18 ${t.includes('319')?'OK':'FAIL'} ${t}`);if(!t.includes('319'))fail++;
 // T18c
 await p.fill('#bn-w','49');await p.locator('#bn-w').blur();await p.goto(BASE+(lang=='ru'?'ru':''));await p.goBack();await p.waitForTimeout(300);
 t=await p.textContent('#bn-total');const wv=await p.inputValue('#bn-w');log.push(`${lang} T18c ${t.includes('319')&&wv=='100'?'OK':'FAIL'} ${t} w=${wv}`);if(!(t.includes('319')&&wv=='100'))fail++;
 // T19
 for(const v of ['300|70|1|1','abc','']){await p.evaluate(v=>sessionStorage.setItem('printabc-banners',v),v);await p.reload();t=await p.textContent('#bn-total');const ok=t.includes('165')&&await p.inputValue('#bn-w')=='100';log.push(`${lang} T19 "${v}" ${ok?'OK':'FAIL'} ${t}`);if(!ok)fail++;}
 // links
 const links=await p.evaluate(()=>({more:document.querySelector('#bn-more').getAttribute('href'),ask:[...document.querySelectorAll('.summary-panel .calc__ask')].map(a=>a.getAttribute('href')),
   bar:document.querySelector('.bottom-bar').innerText.replace(/\s+/g,' '),menu:[...document.querySelectorAll('#mobile-menu > a')].map(a=>a.getAttribute('href')+(a.getAttribute('aria-current')?'*':'')).join(' '),
   foot:[...document.querySelectorAll('.site-footer a')].filter(a=>a.getAttribute('href').includes('banners')).map(a=>a.getAttribute('href')+' '+a.textContent).join(','),
   note:document.querySelector('.order-note').innerText.slice(0,160),spb:getComputedStyle(document.documentElement).scrollPaddingBottom,sw:document.documentElement.scrollWidth}));
 log.push(lang+' more: '+decodeURIComponent(links.more.split('text=')[1]));log.push(lang+' ask: '+links.ask.join(' | '));
 log.push(`${lang} bar: ${links.bar}\n${lang} menu: ${links.menu}\n${lang} footer: ${links.foot}\n${lang} note: ${links.note}\n${lang} scroll-padding-bottom ${links.spb} scrollWidth ${links.sw}`);
 log.push(lang+' console errors: '+errs.length+' '+errs.join(';'));
 await p.goto(url);await p.evaluate(()=>sessionStorage.clear());await p.reload();
 await p.screenshot({path:`${lang}-390.png`,fullPage:true});
 const p2=await b.newPage({viewport:{width:1440,height:900}});await p2.goto(url);await p2.screenshot({path:`${lang}-1440.png`,fullPage:true});
 // nojs
 const c3=await b.newContext({javaScriptEnabled:false,viewport:{width:390,height:900}});const p3=await c3.newPage();await p3.goto(url);
 log.push(lang+' nojs: '+await p3.evaluate(()=>[ '#bn-sum-text','#bn-area','#bn-total'].map(s=>document.querySelector(s).textContent).join(' / ')+' next='+document.querySelector('#bn-next').getAttribute('href')));
 await ctx.close();
}
// stickers bar unchanged
const p4=await b.newPage({viewport:{width:390,height:900}});await p4.goto(BASE+'stickers');log.push('stickers bar: '+await p4.evaluate(()=>document.querySelector('.bottom-bar').innerText.replace(/\s+/g,' ')+' '+[...document.querySelectorAll('.bottom-bar a')].map(a=>a.getAttribute('href')).join(' ')));
console.log(log.join('\n'));console.log('FAIL',fail);await b.close();})();

;(()=>{
const app=document.createElement('div')
app.id='testing';app.hidden=true;document.body.append(app)
const tr=(a,b)=>en?b:a
const suites={like:'RAD-01   /   Like',a11y:'RAD-02   /   A11y',storage:'RAD-03   /   Storage',all:'FirstDay   /   All',api:'API   /   HTTP GET'}
let kind='like',running=false,url='http://localhost:3000/',status='200'
let history=JSON.parse(localStorage.getItem('qaRuns')||'[]')
let selected=history[0];if(selected)kind=selected.kind
function el(parent,tag,text,cls=''){const e=document.createElement(tag);e.className=cls;e.textContent=text;parent.append(e);return e}
function draw(){
 app.replaceChildren()
 const header=el(app,'div','','qahead')
 el(header,'strong','●   Testing')
 for(const [id,title] of Object.entries(suites)){
 const b=button(header,title,()=>{kind=id;selected=history.find(r=>r.kind===id);draw()})
 b.disabled=running;b.classList.toggle('on',id===kind)
 }
 button(header,'×',()=>app.hidden=true)
 const tools=el(app,'div','','qahead')
 if(kind==='api'){
 const field=el(tools,'input','');field.maxLength=1024;field.disabled=running;field.value=url;field.oninput=()=>url=field.value
 el(tools,'span',tr('Ожидаемый код','Expected status'))
 const code=el(tools,'input','');code.value=status;code.maxLength=3;code.disabled=running;code.style.flex='0 0 62px';code.oninput=()=>status=code.value
 }else el(tools,'span',tr('Сохранённые файлы FirstDay  ·  отдельный браузер  ·  данные игрока не меняются','Saved FirstDay files  ·  temporary browser  ·  separate storage'))
 const go=button(tools,running?tr('Проверяю…','Running…'):tr('▶  Запустить','▶  Run'),run);go.className='qago';go.disabled=running
 const body=el(app,'div','','qabody'),side=el(body,'div','','qaslice'),log=el(body,'div','','qalog')
 el(side,'small',tr('ПОСЛЕДНИЕ ЗАПУСКИ','RECENT RUNS'))
 for(const r of history){
 const item=button(side,(r.pass?'✓  ':'×  ')+suites[r.kind]+'\n'+r.time,()=>{selected=r;kind=r.kind;draw()})
 item.disabled=running;item.className=(r.pass?'good':'bad')+(r===selected?' on':'')
 }
 const names={load:tr('Стартовое значение','Initial value'),label:tr('Текстовое имя кнопки','Button name'),focus:tr('Доступность фокуса','Focusable'),storage:tr('Текст и число после перезагрузки','Label and count after reload'),http:'HTTP GET',type:'Content-Type'}
 for(let i=1;i<=3;i++)names['click'+i]=tr('Клик №','Click ')+i
 const why={missing:tr('Кнопка не найдена. Проверь разметку.','No button in the document.'),number:tr('В тексте кнопки нет числа.','No number in button text.'),disabled:tr('Через 2,5 с кнопка всё ещё отключена. Проверь busy.','Button still disabled after 2.5s.'),count:tr('Значение не совпало. Проверь начальное состояние и обработчик клика.','Count mismatch. Check initial state and click handler.'),label:tr('Нужна текстовая подпись, например aria-label.','Provide a label such as aria-label.'),focus:tr('Фокус недоступен. Проверь disabled и tabindex.','Check disabled and tabindex.'),storage:tr('После перезагрузки состояние отличается. Проверь сохранение и чтение localStorage.','Check how you save and restore state.'),status:tr('Статус ответа отличается от ожидаемого. Проверь маршрут.','Unexpected HTTP status. Check the route.'),error:tr('Не удалось выполнить проверку. Подробности выше.','Test could not run. See error above.')}
 el(log,'h2',suites[kind])
 el(log,'p',({like:tr('12 → 13 → 12 → 13. До 2,5 с на каждый шаг. Остановка при первой ошибке.','12 → 13 → 12 → 13. Up to 2.5 s per step, stop on failure.'),a11y:tr('Проверка имени и фокуса. Видимость рамки, Tab и Enter проверь вручную.','Name and focus check. Inspect focus ring, Tab and Enter manually.'),storage:tr('Лайк → перезагрузка → сравнение текста кнопки.','Like → reload → compare button text.'),all:tr('Клики, доступность и сохранение лайка.','Clicks, accessibility and persistence.'),api:tr('Только HTTP на localhost. Один GET без перехода по редиректам. Тайм-аут 6 с.','Local HTTP only. Single GET, no redirects. 6 s timeout.')}[kind]))
 if(running){el(log,'p',tr('Идёт проверка…','Testing…'));return}
 if(!selected)return
 el(log,'strong',(selected.pass?'PASS':'FAIL')+'   /   '+selected.time+'   /   '+selected.ms+' ms'+(selected.path?'   '+selected.path:''),selected.pass?'good':'bad')
 for(const row of selected.rows){
 const box=el(log,'div','','qarow')
 el(box,'strong',(row.reason?'×  ':'✓  ')+names[row.name]+'    ·    '+row.ms+' ms',row.reason?'bad':'good')
 el(box,'div',(row.expected!=null?tr('Ожидалось ','Expected ')+row.expected+'     /     ':'')+tr('Получено ','Actual ')+(row.actual??'—'))
 if(row.reason)el(box,'div',why[row.reason],'bad')
 }
}
async function run(){
 if(running)return
 const start=Date.now();running=true;draw()
 let rows
 try{rows=await desk('tests',kind,{url,status})}catch(e){rows=[{name:'load',reason:'error',actual:e.message,ms:0}]}
 selected={kind,rows,pass:!!rows.length&&rows.every(r=>!r.reason),time:new Date().toLocaleString(),ms:Date.now()-start,path:kind==='api'?url.split(/[?#]/)[0]:''}
 history=[selected,...history].slice(0,20);running=false
 localStorage.setItem('qaRuns',JSON.stringify(history))
 document.dispatchEvent(new CustomEvent('qaResult',{detail:selected}))
 draw()
}
document.addEventListener('qaOpen',e=>{
 if(!running&&e.detail){kind=e.detail;selected=history.find(r=>r.kind===kind)}
 app.hidden=false;draw()
})
document.querySelectorAll('nav button:not(#tests)').forEach(b=>b.addEventListener('click',()=>app.hidden=true))
on('#tests',()=>document.dispatchEvent(new CustomEvent('qaOpen')))
})()

;(()=>{
const panel=$('#work'),feed=$('#feed'),input=$('#question')
let page='',mode=2,busy=false
const tr=(a,b)=>en?b:a
const tasks=[
 ['RAD-01','Переключатель лайка','Like toggle','В FirstDay поправь app.js. Первый клик добавляет лайк (13), повторный снимает (12). Проверь три клика.','In FirstDay edit app.js. The first click likes (13), the second unlikes (12). Test three clicks.'],
 ['RAD-02','Доступная кнопка','Accessible button','В index.html и style.css добавь подпись для скринридера и заметную рамку фокуса. Проверь Tab и Enter.','Add an accessible name and a focus ring in index.html and style.css. Test Tab and Enter.'],
 ['RAD-03','Память радио','Remember likes','Сохраняй лайк через localStorage. После обновления страницы счётчик и сердце должны совпасть.','Persist the like in localStorage. Refresh and check the count and icon.']
]
let state
const key=()=> 'firstday-v2-'+mode
function persist(){localStorage.setItem(key(),JSON.stringify(state))}
function log(name,text){state.chat.push([name,text]);persist()}
function node(parent,tag,text,cls=''){const el=document.createElement(tag);el.className=cls;el.textContent=text;parent.append(el);return el}
function redraw(){if(page)open(page)}
function open(view){
 page=view;panel.hidden=!view;if(!view)return
 feed.replaceChildren();$('#compose').hidden=view==='board'
 $('#topic').textContent=view==='board'?tr('План спринта  /  FirstDay','Sprint  /  FirstDay'):view==='team'?tr('Команда  /  Дейлик','Team  /  Daily'):'Misha   ·   '+tr('Локальный наставник','Local mentor')
 if(view==='board')return board()
 const ai=view==='ai'
 input.placeholder=ai?tr('Спроси про код. Миша помнит недавние сообщения.','Ask about code. I remember recent messages.'):tr('Сообщение команде…','Message the team…')
 if(ai&&mode===1)node(feed,'p',tr('Занятие 1 • События JavaScript. Найди обработчик onclick в app.js. Подумай, как хранить состояние лайка в переменной и менять его при каждом клике.','Lesson 1 • Find onclick in app.js. How would a Boolean keep track of the like?'))
 for(const [name,text] of ai?state.ai:state.chat){node(feed,'strong',name);node(feed,'p',text)}
 if(busy)node(feed,'p',tr('Модель отвечает…','Thinking…'))
 feed.scrollTop=feed.scrollHeight
}
function board(){
 const lanes=en?['Backlog','Doing','Review','Testing','Done']:['Бэклог','В работе','Ревью','Проверка','Готово']
 const grid=node(feed,'div','','board')
 lanes.forEach((name,n)=>{
 const col=node(grid,'div','','lane');node(col,'strong',name)
 tasks.forEach((t,i)=>{if(state.steps[i]===n)button(col,t[0]+'\n'+t[en?2:1],()=>{state.i=i;persist();redraw()}).className='ticket'+(i===state.i?' chosen':'')})
 })
 const i=state.i,t=tasks[i],stage=state.steps[i]
 node(feed,'h2',t[0]+'   '+t[en?2:1]);node(feed,'p',t[en?4:3])
 if(mode===1&&stage<4){
 const coach=[
 tr('Прочитай критерии выше и нажми «Взять задачу». Работа сохранится в колонке «В работе».','Read the criteria, then click Start to claim this ticket.'),
 [tr('В редакторе открой FirstDay → app.js. В onclick пригодятся уроки 3 и 4. Сохрани файл, запусти FirstDay и проверь лайк слева.','Open FirstDay → app.js. Use lessons 3 and 4 in onclick. Save and run FirstDay, then check Like on the left.'),tr('Открой index.html и style.css. Добавь aria-label и стиль :focus-visible. Проверь клавиши Tab и Enter.','Open index.html and style.css. Add aria-label and :focus-visible. Try Tab and Enter.'),tr('В app.js прочитай localStorage при загрузке и обновляй его после клика. Проверь результат клавишей F5.','Read localStorage on load and update it after each click. Press F5 to test.')][i],
 tr('Сверь замечания с кодом. Можно вернуть задачу на доработку или перейти к тестам.','Compare the feedback with your code. Rework the task or proceed to testing.'),
 tr('Запусти Testing и сравни фактические значения с ожидаемыми. После проверки вернись сюда и закрой задачу.','Run Testing and compare actual and expected values. Come back here to finish the ticket.')
 ]
 node(feed,'p',tr('Миша  /  ','Misha  /  ')+coach[stage],'fieldguide')
 }
 if(state.notes[i])node(feed,'p',tr('Мнение ИИ · сверь с тестом. ','AI advice · verify with tests. ')+state.notes[i])
 if(stage===2&&busy)node(feed,'p',tr('Проверяю FirstDay…','Reviewing FirstDay…'))
 const advance=n=>{
 if(i===0&&n!==4)state.check=null;state.steps[i]=n;log('Board',t[0]+' → '+lanes[n]);if(n===4)desk('reward');redraw()
 }
 if(stage===0)button(feed,tr('Взять задачу','Start'),()=>advance(1))
 if(stage===1)button(feed,tr('ИИ-ревью FirstDay','Review FirstDay'),async()=>{
 if(busy)return
 busy=true;advance(2)
 try{
 const code=[...opened.values()].filter(f=>f.id<3).map(f=>f.name+'\n'+f.model.getValue().slice(0,1000)).join('\n')
 if(!code)throw Error('Open FirstDay')
 state.notes[i]=await desk('mentor',tr('Проверь код. Кратко по-русски укажи, что выполнено и что исправить. Задача: ','Review this code briefly. Task: ')+t[en?4:3]+'\n'+code)
 }catch(e){state.notes[i]=e.message;state.steps[i]=1}
 finally{busy=false;persist();redraw()}
 })
 if(stage===2&&!busy&&state.notes[i])button(feed,tr('Тестировать вручную','Manual check'),()=>advance(3))
 if(stage===2||stage===3)button(feed,tr('На доработку','Rework'),()=>advance(1))
 if(stage===3){
 button(feed,tr('Открыть Testing','Open Testing'),()=>document.dispatchEvent(new CustomEvent('qaOpen',{detail:['like','a11y','storage'][i]})))
 if(i===0&&state.check)node(feed,'strong',state.check+(state.check==='12 → 13 → 12 → 13'?' ✓':' · FAIL'))
 }
 if(stage===3&&(i!==0||state.check==='12 → 13 → 12 → 13'))button(feed,tr('Проверил в браузере · Готово','I verified it · Done'),()=>advance(4))
 button(feed,tr('К редактору','Edit'),()=>open(''))
}
document.addEventListener('qaResult',({detail:r})=>{
 if(!state||!['like','all'].includes(r.kind))return
 const steps=r.rows.filter(row=>row.name==='load'||row.name.startsWith('click')).slice(0,4)
 state.check=steps.map(row=>row.actual??'—').join(' → ')
 persist();redraw()
})
async function send(){
 const q=input.value.trim(),isAI=page==='ai';if(!q||busy)return
 input.value='';const list=isAI?state.ai:state.chat;list.push([tr('Вы','You'),q]);busy=true;persist();redraw()
 const t=tasks[state.i]
 try{
 const speaker=isAI?tr('Миша','Misha'):/вик[аеу]|vika|qa/i.test(q)?'Vika':'Alex'
 const role=isAI?'Миша, внимательный наставник по разработке. Подводи к решению одним конкретным шагом.':speaker==='Vika'?'Вика, тестировщица команды. Помоги воспроизвести проблему.':'Алекс, тимлид небольшой команды. Общайся на равных как в рабочем чате.'
 const history=list.slice(-9,-1).map(([name,text])=>name+': '+text.slice(0,250)).join('\n')
 const last=JSON.parse(localStorage.getItem('qaRuns')||'[]').find(r=>r.kind===['like','a11y','storage'][state.i])
 const report=last?JSON.stringify(last.rows).slice(0,650):'—'
 const prompt=role+'\n'+tr('Ответь по-русски.','Reply in English.')+'\n'+t[0]+' '+t[en?4:3]+'\nLast test: '+report+'\nHistory:\n'+history+'\nUser: '+q
 list.push([speaker,await desk('mentor',prompt)])
 }catch(e){list.push(['Studio',e.message])}
 finally{busy=false;persist();redraw()}
}
on('#send',send);input.onkeydown=e=>{if(e.key==='Enter'&&!e.shiftKey){e.preventDefault();send()}}
desk('mode').then(options=>{
 mode=options.mode;if(options.english){en=true;labels()}
 state=JSON.parse(localStorage.getItem(key())||'null')||{steps:[0,0,0],i:0,chat:[],ai:[],notes:{}}
 if(!state.chat.length){
 log('Alex',tr('Доброе утро! Сегодня работаем над карточкой Afterglow. Начни с RAD-01 на доске ▥.','Morning! Today we improve Afterglow. Start RAD-01 on ▥.'))
 log('Vika · QA',tr('Сейчас второй клик не снимает лайк. Проверь и обновление страницы.','A second click cannot remove a like. Check refresh too.'))
 }
 for(const v of ['board','team','ai'])on('#'+v,()=>open(page===v?'':v))
 on('#return',()=>open(''))
 if(mode===0)open('team')
})
})()

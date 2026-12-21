;(()=>{
const txt=(ru,eng)=>en?eng:ru
const units=[
 ['first.js',['Первый лайк','First like'],['Счётчик хранит число. Функция solve получает текущее значение likes. Слово return отдаёт результат обратно приложению.','A counter holds a number. The solve function receives the current count as likes. The return statement hands the result to the app.'],['Прибавь один лайк. Для 12 должно получиться 13.','Add one like. For 12 the result should be 13.'],'likes','likes','return likes + 1;',[[[12],13],[[0],1],[[49],50]]],
 ['title.js',['Название трека','Track title'],['Строки записывают в кавычках. Оператор + склеивает строки, включая пробелы.','Write strings inside quotes. The + operator joins strings, including spaces.'],['Верни имя исполнителя и трек через " / ". Пример: Nova / Rain.','Return artist and track separated by " / ". Example: Nova / Rain.'],'artist, track','track','return artist + " / " + track;',[[['Nova','Rain'],'Nova / Rain'],[['Miso','Sun'],'Miso / Sun']]],
 ['toggle.js',['Состояние кнопки','Toggle state'],['Boolean хранит true или false. Оператор ! меняет логическое значение на противоположное.','A Boolean is true or false. The ! operator inverts it.'],['Верни новое состояние liked после нажатия. Повторный клик должен снять лайк.','Return the new liked state. The second click should undo the first.'],'liked','liked','return !liked;',[[[true],false],[[false],true]]],
 ['heart.js',['Условие','Conditional logic'],['Условие if выбирает ветку. return сразу завершает функцию. Код после него в этой ветке не выполнится.','An if statement chooses a branch. A return ends the function immediately.'],['Если liked уже true, вычти 1 из count. Иначе прибавь 1.','If liked is already true, subtract 1 from count. Otherwise add 1.'],'count, liked','count','if (liked) return count - 1;\nreturn count + 1;',[[[13,true],12],[[12,false],13],[[2,true],1]]],
 ['queue.js',['Очередь плеера','Play queue'],['Массив — упорядоченный список. Первый элемент имеет индекс 0, а длину хранит свойство length.','An array is an ordered list. Index 0 is the first item. The length property tells you how many items there are.'],['Верни последний трек. Если очередь пуста, верни null.','Return the last track. If the queue is empty, return null.'],'tracks','tracks[0]','if (!tracks.length) return null;\nreturn tracks[tracks.length - 1];',[[[['Sun','Rain','Sky']],'Sky'],[[[]],null],[[['One']],'One']]],
 ['player.js',['Данные сервера','Server data'],['Объект связывает имена и значения. Запись data.track.title читает вложенное поле, а ?. помогает при отсутствии данных.','Objects store named values. data.track.title reads a nested field. Optional chaining ?. handles missing data.'],['Достань название трека из data.track.title. Если трека нет, верни строку "Offline".','Read data.track.title. If the track is missing return "Offline".'],'data','data.title','return data.track?.title ?? "Offline";',[[[{track:{title:'Afterglow'}}],'Afterglow'],[[{track:null}],'Offline'],[[{}],'Offline']]]
]
const clues=[
 ['Сохрани likes в выражении и используй оператор +. Так сработает и для 0, и для 49.','Keep likes in the expression and use +. It should work for both 0 and 49.'],
 ['Сложи три части: artist, строку с разделителем и track.','Join artist, a string separator and track.'],
 ['Поставь знак отрицания перед именем параметра.','Put the negation operator before the argument name.'],
 ['Проверь liked внутри if. В одной ветке нужен минус, во второй плюс.','Check liked with if. Subtract in one branch and add in the other.'],
 ['У пустого массива длина равна нулю. Последний индекс на единицу меньше длины.','An empty array has length zero. The last index is one less than length.'],
 ['После track используй ?. и задай запасное значение через ??.','Use ?. after track and provide a fallback with ??.']
]
const key='studio.radio.lessons.v1'
const data=JSON.parse(localStorage.getItem(key)||'null')||{code:{},done:[],i:0,guide:true}
const persist=()=>localStorage.setItem(key,JSON.stringify(data))
const app=document.createElement('div'),ring=document.createElement('div'),tip=document.createElement('div')
app.id='academy';ring.id='spot';tip.id='coach'
app.hidden=ring.hidden=tip.hidden=true
document.body.append(app,ring,tip)
app.innerHTML='<div id="aBar"><strong>◩　Localhost　 /　 JS</strong><span></span><button id="aGuide">?</button><button id="aClose">×</button></div><div id="aNav"></div><div id="aLesson"><small></small><h1></h1><p></p><div id="aTask"></div><button id="aHint"></button><pre hidden id="aExample"></pre><button id="aAsk"></button><div id="aReply"></div></div><div id="aCode"><div id="aTools"><span></span><button id="aReset">↺</button><button id="aRun"></button></div><div id="aEditor"></div><div id="aLog"></div></div>'
let view,step=0,running=false,revision=0,passed=false,hint=0
function buttonLabel(sel,a,b){$(sel).textContent=txt(a,b)}
function clear(){ring.hidden=tip.hidden=true}
function guide(){
 clear()
 if(!data.guide)return
 const path=[
 ['#launchers [data-app=academy]',txt('Открой «Уроки»','Open Lessons'),txt('Нажми на книгу. Здесь можно писать код, не меняя файлы своих проектов.','Click the book. Exercises never change your project files.')],
 ['#aTask',txt('Сначала прочитай задачу','Read the task'),txt('Слева цель, справа код. Нажми на условие, чтобы перейти к редактору.','Your goal is on the left. Click the task to move to your code.')],
 ['#aEditor',txt('Измени функцию','Edit the function'),txt('Исправь строку с return. Черновик сохраняется автоматически. Если застрял, открой подсказку.','Edit the return statement. Drafts save automatically. Open the hint if needed.')],
 ['#aRun',txt('Проверь решение','Test your solution'),txt('Запусти функцию на нескольких наборах данных. Сравни результат с ожидаемым.','Run your function against several inputs. Compare actual and expected values.')]
 ]
 if(step>=path.length)return
 const [sel,title,detail]=path[step],target=$(sel)
 if(!target||!target.offsetWidth)return
 const r=target.getBoundingClientRect()
 Object.assign(ring.style,{top:r.top-4+'px',left:r.left-4+'px',width:r.width+8+'px',height:r.height+8+'px'})
 tip.replaceChildren()
 const titleEl=document.createElement('strong');titleEl.textContent=(step+1)+' / 4    '+title;tip.append(titleEl)
 const p=document.createElement('p');p.textContent=detail;tip.append(p)
 button(tip,txt('Скрыть гайд','Hide guide'),()=>{data.guide=false;persist();clear()})
 if(step===1)button(tip,txt('К коду →','Edit →'),()=>$('#aTask').click())
 tip.style.left=(step===0?r.right+18:step===1?r.right+24:r.left-341)+'px'
 tip.style.top=Math.min(494,Math.max(52,r.top-4))+'px'
 ring.hidden=tip.hidden=false
}
function refresh(){
 const i=data.i,u=units[i]
 $('#aNav').replaceChildren()
 $('#aBar span').textContent=txt('Основы JavaScript','JavaScript basics')+'    '+data.done.length+' / '+units.length
 units.forEach((v,j)=>{const b=button($('#aNav'),(data.done.includes(j)?'✓  ':'0'+(j+1)+'  ')+v[1][+en],()=>{if(!running){data.i=j;persist();load()}});b.classList.toggle('on',i===j)})
 $('#aLesson small').textContent='AFTERGLOW     /     0'+(i+1)
 $('#aLesson h1').textContent=u[1][+en];$('#aLesson p').textContent=u[2][+en];$('#aTask').textContent=u[3][+en]
 $('#aTools span').textContent=u[0]
 buttonLabel('#aRun','▶  Проверить','▶  Run tests');buttonLabel('#aHint','Подсказка','Hint');buttonLabel('#aAsk','Спросить Мишу','Ask Misha')
}
function starter(u){return 'function solve('+u[4]+') {\n  return '+u[5]+';\n}'}
function load(){
 revision++;passed=false;hint=0;refresh()
 $('#aExample').hidden=true;$('#aReply').textContent='';$('#aLog').textContent=txt('Здесь появятся результаты проверки.','Test results will appear here.')
 const u=units[data.i]
 view.setValue(data.code[data.i]??starter(u));view.setPosition({lineNumber:2,column:3})
 step=1;guide()
}
async function open(){
 if(!app.hidden)return
 app.hidden=false;clear();document.body.classList.add('inLesson')
 if(!view){
 await new Promise(resolve=>require(['vs/editor/editor.main'],resolve))
 view=monaco.editor.create($('#aEditor'),{language:'javascript',theme:'night',automaticLayout:true,fontSize:17,lineHeight:28,minimap:{enabled:false},wordWrap:'on',scrollBeyondLastLine:false})
 view.onDidChangeModelContent(e=>{
 if(e.isFlush)return
 revision++;passed=false;$('#aReply').textContent='';data.code[data.i]=view.getValue();persist()
 step=3;guide();$('#aLog').textContent=txt('Изменения сохранены. Запусти проверку.','Saved. Run the tests.')
 })
 view.addCommand(monaco.KeyMod.CtrlCmd|monaco.KeyCode.Enter,test)
 }
 load()
}
function close(){app.hidden=true;clear();document.body.classList.remove('inLesson')}
function line(content,cls){const row=document.createElement('div');row.className=cls;row.textContent=content;$('#aLog').append(row)}
async function test(){
 if(running||!view)return
 running=true;clear();step=4
 const u=units[data.i],ver=revision,code=view.getValue()
 const log=$('#aLog');log.textContent=txt('Проверяю…','Running…')
 try{
 const result=await desk('exercise',code,u[7].map(c=>c[0]))
 if(ver!==revision)return
 log.replaceChildren()
 if(result.error||!Array.isArray(result.values)){line(result.error||'Invalid result','bad');return}
 passed=true
 u[7].forEach(([args,value],n)=>{
 const got=result.values[n],want=JSON.stringify(value),ok=got===want
 passed=passed&&ok
 line((ok?'✓  ':'×  ')+'solve('+JSON.stringify(args).slice(1,-1)+')  →  '+got+(ok?'':txt('   ·   ожидалось ','   ·   expected ')+want),ok?'good':'bad')
 })
 if(!passed){line(txt('Исправь код и повтори. Подсказка слева.','Edit and retry. A hint is available on the left.'),'');return}
 if(!data.done.includes(data.i))data.done.push(data.i)
 data.guide=false;persist();hint=0;$('#aExample').hidden=true;refresh()
 const next=units.findIndex((_,j)=>!data.done.includes(j))
 button(log,next<0?txt('К задачам команды →','Team board →'):txt('Следующий урок →','Next lesson →'),()=>{if(!passed)return;if(next<0){close();if(!$('#work').hidden)$('#return').click();$('#board').click()}else{data.i=next;persist();load()}})
 }catch(e){log.textContent=e.message}finally{running=false}
}
on('#aTask',()=>{step=2;guide();view?.focus()})
on('#aGuide',()=>{data.guide=true;persist();step=1;guide()})
on('#aHint',()=>{
 clear();hint=(hint+1)%3
 $('#aExample').textContent=hint===1?clues[data.i][+en]:units[data.i][6];$('#aExample').hidden=!hint
 $('#aHint').textContent=[txt('Подсказка','Hint'),txt('Показать решение','Show solution'),txt('Скрыть','Hide')][hint]
})
on('#aRun',test)
on('#aClose',close)
on('#aReset',()=>{if(!view)return;view.executeEdits('restore',[{range:view.getModel().getFullModelRange(),text:starter(units[data.i])}]);view.focus()})
on('#aAsk',async()=>{
 clear();const ver=revision,report=$('#aLog').textContent.slice(0,400)
 const b=$('#aAsk');b.disabled=true;$('#aReply').textContent=txt('Миша печатает…','Typing…')
 try{const response=await desk('mentor',txt('Ты Миша, наставник. Дай одну подсказку по коду без готового решения.','Give one hint in English without the answer.')+'\n'+units[data.i][3][+en]+'\n'+view.getValue().slice(0,1400)+'\n'+report)
 if(ver===revision)$('#aReply').textContent=response
 }catch(e){$('#aReply').textContent=e.message}finally{b.disabled=false}
})
on('#lessons',()=>{if(app.hidden){$('#testing').hidden=true;if(!$('#work').hidden)$('#return').click();open()}else close()})
document.addEventListener('courseReady',e=>{if(e.detail===1)guide()})
document.addEventListener('courseApp',e=>{if(e.detail==='academy')open();else close()})
document.querySelectorAll('nav button:not(#lessons)').forEach(b=>b.addEventListener('click',close))
$('#lang').addEventListener('click',()=>{if(!app.hidden){refresh();guide()}})
})()

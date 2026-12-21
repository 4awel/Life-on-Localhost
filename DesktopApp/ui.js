const $=s=>document.querySelector(s),on=(s,f)=>$(s).onclick=f
let en=false,current,editor,tracks=[],i=0
function labels(){
 if(!$("#bottom").hidden){const g=sessions.get(root());if(g)selectPane(g,g.current)}
 $('#add').textContent=en?'+ Open files':'+ Открыть файлы'
 $('#music').textContent=en?'Add tracks':'Добавить'
 $('#folder').textContent=en?'+ Folder':'+ Папка';$('#lang').textContent=en?'RU':'EN'
 $('#save').textContent=en?'Save':'Сохранить'
 $('#msg').textContent=en?'Run opens saved FirstDay files':'▶ Запуск сохранённых файлов FirstDay'
}
labels();on('#lang',()=>{en=!en;labels()})
setInterval(()=>$('time').textContent=new Date().toLocaleTimeString(),1000)
const audio=$('audio')
function play(){if(!tracks.length)return;const t=tracks[i%tracks.length];URL.revokeObjectURL(audio.src);audio.src=URL.createObjectURL(t);$('#track').textContent=t.name;audio.play().catch(()=>$('#track').textContent='Unsupported audio')}
on('#music',()=>$('#pick').click());$('#pick').onchange=e=>{tracks=[...e.target.files];i=0;play()}
audio.onended=$('#next').onclick=()=>{i++;play()}
on('#go',()=>navigate());$('#url').onkeydown=e=>{if(e.key==='Enter')$('#go').click()}
on('#tools',()=>desk('dev'));on('#run',()=>desk('web'))
async function save(){if(document.body.classList.contains('inLesson'))return msg(en?'Exercise saved automatically':'Урок сохранён автоматически');const f=current;if(!f)return;const v=f.model.getValue();try{await desk('save',f.id,v);f.saved=v;f.refresh();$('#msg').textContent='✓ '+f.name}catch(e){$('#msg').textContent=e.message}}
on('#save',save)
const root=()=>Number($('#roots').value),msg=text=>$('#msg').textContent=text
const opened=new Map(),folders=new Map(),sessions=new Map()
let other,active,drag
function navigate(){
 try{const a=$('#url').value.trim(),url=new URL(/^https?:/.test(a)?a:'http://'+a)
 if(!['http:','https:'].includes(url.protocol))throw Error('HTTP(S) only')
 desk('web',url.href).catch(report)}catch(e){report(e)}
}
function report(e){msg(e.message)}
function button(parent,text,fn){
 const b=document.createElement('button');b.textContent=text;b.onclick=fn;parent.append(b);return b
}
function activate(view){
 active=view;current=[...opened.values()].find(f=>f.model===view.getModel())
 for(const f of opened.values()){f.tab.classList.toggle('on',f===current);f.entry?.classList.toggle('on',f===current)}
 if(current)msg(current.path||current.name)
}
function show(f,view=active||editor){
 if(!f)return
 if(view===other)$('#second').hidden=false
 view.setModel(f.model);activate(view);view.focus()
}
function add(list,entry,identity){
 for(const f of list){
 const key=identity||'file:'+f.id
 f.saved=f.value;f.model=monaco.editor.createModel(f.value,undefined,monaco.Uri.file('/project/'+f.id+'/'+f.name))
 f.entry=entry||button($('#files'),f.name,()=>show(f))
 f.path=identity;opened.set(key,f)
 f.tab=button($('#tabs'),f.name,()=>{})
 f.tab.title=identity||f.name
 f.tab.onmousedown=e=>{if(e.button===0){drag={f,x:e.clientX,y:e.clientY};e.preventDefault()}}
 const close=document.createElement('span');close.textContent=' ×';close.style.color='#aaa4b0'
 close.onmousedown=e=>e.stopPropagation()
 close.onclick=()=>{
 if(f.model.getValue()!==f.saved)return msg('Сначала сохрани файл / Save file first')
 if(opened.size===1)return
 opened.delete(key);f.tab.remove()
 const next=opened.values().next().value
 if(editor.getModel()===f.model)show(next,editor)
 if(other.getModel()===f.model)show(next,other)
 if(!identity)f.entry.remove()
 f.model.dispose()
 }
 f.refresh=()=>{f.tab.textContent=f.name+(f.model.getValue()===f.saved?'':' •');f.tab.append(close)}
 f.refresh();f.model.onDidChangeContent(f.refresh)
 }
 if(list.length)show(list[0])
}
function half(e){
 const r=$('#panes').getBoundingClientRect()
 return e.clientY>=r.top&&e.clientY<=r.bottom&&e.clientX>=r.left?(e.clientX>r.left+r.width/2?1:0):-1
}
document.addEventListener('mousemove',e=>{
 if(!drag)return
 const side=half(e);$('#target').hidden=side<0;$('#target').style.inset=side?'0 0 0 50%':'0 50% 0 0'
})
document.addEventListener('mouseup',e=>{
 if(!drag)return
 const f=drag.f,side=half(e);drag=null;$('#target').hidden=true
 if(side===0&&$('#second').hidden&&current)show(current,other)
 show(f,side<0?active:side?other:editor)
})
on('#split',()=>{if($('#second').hidden)show(current,other);else{$('#second').hidden=true;activate(editor);editor.focus()}})
async function tree(parent,id,base='',level=0){
 const items=await desk('list',id,base);if(!folders.has(id))return;parent.replaceChildren()
 for(const item of items){
 const path=base?base+'/'+item.name:item.name,key=folders.get(id).root+'/'+path
 const b=button(parent,item.name,async()=>{
 try{
 if(root()!==id){$('#roots').value=String(id);changeRoot()}
 if(item.dir){
 b.classList.toggle('expanded');sub.hidden=!sub.hidden
 if(!sub.hidden)await tree(sub,id,path,level+1)
 }else if(opened.has(key))show(opened.get(key))
 else {
 const entry=await desk('read',id,path)
 if(folders.has(id)&&b.isConnected&&!opened.has(key))add([{...entry,owner:id}],b,key)
 }
 }catch(e){report(e)}
 })
 b.title=key;b.style.paddingLeft=8+level*13+'px'
 const sub=document.createElement('div')
 if(!item.dir)b.dataset.ext=item.name.split('.').pop();if(item.dir){b.className='dir';sub.hidden=true;parent.append(sub)}
 }
}
function explorer(){$('#tree').hidden=false;$('#changes').hidden=true;$('#heading').textContent='EXPLORER'}
function changeRoot(){
 explorer();$('#files').hidden=root()!==-1
 for(const [id,f] of folders)f.head.classList.toggle('selected',id===root())
 if(sessions.get(root())?.url)$('#url').value=sessions.get(root()).url
 else $('#url').value='http://localhost:3000'
 if(!$('#bottom').hidden){$('#bottom').hidden=true;if(sessions.has(root()))terminal()}
}
function unmount(f,confirmed=false){
 if(!folders.has(f.id))return
 const g=sessions.get(f.id),header=f.head.parentElement
 const files=[...opened.entries()].filter(([,v])=>v.owner===f.id)
 if(files.some(([,v])=>v.model.getValue()!==v.saved))return msg(en?'Save your changes first':'Сначала сохрани изменения в этой папке')
 if(!confirmed&&g?.items.some(p=>p.live)){
  if(header.querySelector('.askStop'))return
  const ask=document.createElement('div');ask.className='askStop'
  ask.textContent=en?'Stop terminals and remove folder?':'Закрыть терминалы и убрать папку?'
  button(ask,en?'Remove':'Убрать',()=>unmount(f,true))
  button(ask,en?'Cancel':'Отмена',()=>ask.remove())
  header.append(ask);return
 }
 const wasActive=root()===f.id
 if(g){
  sessions.delete(f.id)
  for(const p of g.items){panes.delete(p.key);p.observer.disconnect();p.t.dispose()}
  g.tab.remove();g.el.remove()
 }
 for(const [key,v] of files){
  opened.delete(key);v.tab.remove()
  for(const view of [editor,other])if(view.getModel()===v.model)view.setModel(null)
  v.model.dispose()
 }
 const next=opened.values().next().value
 if(editor&&!editor.getModel()&&next)editor.setModel(next.model)
 if(other&&!other.getModel())$('#second').hidden=true
 if(active)activate(active.getModel()?active:editor)
 folders.delete(f.id);f.el.remove();header.remove()
 $('#roots').querySelector('option[value="'+f.id+'"]').remove()
 if(wasActive){$('#roots').value=folders.keys().next().value??-1;changeRoot()}
 desk('unmount',f.id).catch(report)
 msg(en?'Folder removed from workspace. Files kept.':'Папка убрана из редактора. Файлы на диске сохранены.')
}
async function mount(list){
 for(const f of list){
 if(!folders.has(f.id)){
 const header=document.createElement('div');header.className='folderHead'
 f.head=button(header,'▾ '+f.name,()=>{
 if(root()===f.id){f.el.hidden=!f.el.hidden;f.head.textContent=(f.el.hidden?'▸ ':'▾ ')+f.name}
 $('#roots').value=f.id;changeRoot();msg(f.root)
 })
 f.head.title=f.root
 const launch=button(header,'>_',()=>{$('#roots').value=f.id;changeRoot();terminal()})
 launch.title='Terminal · '+f.root
 const remove=button(header,'×',()=>unmount(f))
 remove.className='unmount';remove.title=en?'Remove from workspace':'Убрать из рабочего пространства'
 f.el=document.createElement('div');$('#folders').append(header,f.el);folders.set(f.id,f)
 $('#roots').add(new Option(f.name,f.id));await tree(f.el,f.id)
 }
 $('#roots').value=f.id;changeRoot();msg(f.root)
 }
}
$('#roots').onchange=changeRoot
on('#folder',async()=>{try{await mount(await desk('folder'))}catch(e){report(e)}})
on('#rescan',async()=>{const id=root();if(id<0)return;try{await tree(folders.get(id).el,id);explorer()}catch(e){report(e)}})
on('#explore',explorer);on('#radio',()=>$('section').hidden=!$('section').hidden)
async function git(mode){
 if(root()<0)return msg('Добавь папку / Add folder')
 $('#tree').hidden=true;$('#changes').hidden=false;$('#heading').textContent='SOURCE CONTROL'
 try{$('pre').textContent=await desk('git',root(),mode)||'✓ Clean'}catch(e){$('pre').textContent=e.message}
}
on('#git',()=>git());on('#refresh',()=>git());on('#diff',()=>git('diff'))
const panes=new Map()
let nextPane=0
function interrupt(){
 const p=sessions.get(root())?.current
 if(p&&p.live)desk('input',p.key,'\x03').catch(report)
}
on('#stop',interrupt);on('#hide',()=>$('#bottom').hidden=true)
function selectPane(g,p){
 g.current=p
 for(const item of g.items)item.el.classList.toggle('chosen',item===p)
 g.url=p.url||g.items.find(i=>i.url)?.url
 if(root()===g.id){
  if(g.url)$('#url').value=g.url
  $('#cwd').textContent=folders.get(g.id).root
  $('#divide').textContent=g.items.length===1?(en?'◫ Split':'◫ Разделить'):g.solo?(en?'◫ Restore':'◫ Обе панели'):(en?'□ Zoom':'□ Развернуть')
 }
}
function arrange(g){
 for(const p of g.items){
  p.el.hidden=g.solo&&p!==g.current
  if(p.el.clientWidth)p.fit.fit()
 }
 selectPane(g,g.current)
 if(!$('#bottom').hidden&&root()===g.id)g.current.t.focus()
}
terminalOutput((key,data)=>{
 const p=panes.get(key);if(!p)return
 const g=p.group
 if(data===null){
  p.live=false;p.url=null
  if(g.items.length===2){
   g.items=g.items.filter(item=>item!==p)
   p.observer.disconnect();p.t.dispose();p.el.remove();panes.delete(key)
   g.current=g.items[0];g.solo=false;arrange(g)
  }else{
   g.tab.classList.remove('live');p.t.writeln('\r\n[exit]');g.url=null
  }
  return
 }
 p.t.write(data)
 const url=data.replace(/\x1b\[[0-9;]*m/g,'').match(/https?:\/\/(?:localhost|127\.0\.0\.1):\d+/)
 if(url){p.url=url[0];if(g.current===p||!g.current.url)selectPane(g,g.current)}
})
function createPane(g){
 const el=document.createElement('div');g.el.append(el)
 const t=new Terminal({fontSize:13,fontFamily:'Menlo, Consolas, monospace',theme:{background:'#19181b'},scrollback:3000})
 const fit=new FitAddon.FitAddon();t.loadAddon(fit);t.open(el)
 const key=g.id+':'+(++nextPane)
 const p={key,t,fit,el,group:g,live:false};g.items.push(p);panes.set(key,p)
 t.onData(data=>desk('input',key,data).catch(report))
 el.addEventListener('focusin',()=>selectPane(g,p))
 el.addEventListener('mousedown',()=>selectPane(g,p))
 p.observer=new ResizeObserver(()=>{if(el.clientWidth){fit.fit();if(p.live)desk('size',key,{cols:t.cols,rows:t.rows}).catch(report)}})
 p.observer.observe(el)
 return p
}
async function startPane(g){
 arrange(g)
 const p=g.current
 if(p.live)return
 try{
  p.live=true
  await desk('start',p.key,{cols:p.t.cols,rows:p.t.rows})
  if(p.live)g.tab.classList.add('live')
 }catch(e){p.live=false;report(e)}
}
async function terminal(){
 const id=root();if(id<0)return msg('Добавь папку / Add folder')
 $('#bottom').hidden=false
 for(const [n,g] of sessions){g.el.hidden=n!==id;g.tab.classList.toggle('active',n===id)}
 let g=sessions.get(id)
 if(!g){
  const el=document.createElement('div');$('#shells').append(el)
  const tab=button($('#terminalTabs'),folders.get(id).name,()=>{$('#roots').value=id;changeRoot();terminal()})
  tab.title=folders.get(id).root;tab.classList.add('active')
  g={id,el,tab,items:[],solo:false};sessions.set(id,g)
  g.current=createPane(g)
 }
 await startPane(g)
}
on('#divide',async()=>{
 const g=sessions.get(root());if(!g)return
 if(g.items.length===1){
  if(g.current.live)g.current=createPane(g)
  await startPane(g)
 }else{g.solo=!g.solo;arrange(g)}
})
on('#termBtn',terminal)
require.config({paths:{vs:'node_modules/monaco-editor/min/vs'}})
require(['vs/editor/editor.main'],async()=>{
 monaco.editor.defineTheme('night',{base:'vs-dark',inherit:true,rules:[{token:'keyword',foreground:'ff6188'},{token:'string',foreground:'ffd866'},{token:'number',foreground:'ab9df2'}],colors:{'editor.background':'#2d2a2e'}})
 function pane(sel){
 const view=monaco.editor.create($(sel),{model:null,automaticLayout:true,theme:'night',fontSize:15,lineHeight:24,minimap:{enabled:false},wordWrap:'on'})
 view.addCommand(monaco.KeyMod.CtrlCmd|monaco.KeyCode.KeyS,save)
 view.onDidFocusEditorText(()=>activate(view));return view
 }
 editor=pane('#editor');other=pane('#second');active=editor
 add(await desk('demo'));on('#add',async()=>{try{add(await desk('open'))}catch(e){report(e)}})
})

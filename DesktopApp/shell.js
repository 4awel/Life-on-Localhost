;(()=>{
const home=document.createElement('div'),dock=document.createElement('div')
home.id='home';dock.id='dock'
home.innerHTML='<canvas width="1280" height="720"></canvas><div id="status"><strong>◩　Localhost</strong><span></span><button></button></div><div id="launchers"></div><div id="clock"><div></div><span></span></div><div id="hint"></div>'
document.body.append(home,dock)
const c=home.querySelector('canvas').getContext('2d')
let seed=191
function rnd(){seed=(seed*16807)%2147483647;return seed/2147483647}
function rect(x,y,w,h,color){c.fillStyle=color;c.fillRect(x,y,w,h)}
function gradient(y,h,...colors){
 const g=c.createLinearGradient(0,y,0,y+h)
 colors.forEach((v,i)=>g.addColorStop(i/(colors.length-1),v));rect(0,y,1280,h,g)
}
gradient(0,480,'#191a48','#534788','#c66b94','#fc967f','#ffd5a1')
for(let i=0;i<195;i++)rect(rnd()*1280,rnd()*250,1,1,'#ffffff95')
const light=c.createRadialGradient(785,366,55,785,366,360)
light.addColorStop(0,'#ffb566');light.addColorStop(1,'#ff987500')
rect(0,0,1280,480,light)
c.fillStyle='#ffebbb';c.beginPath();c.arc(785,366,77,0,Math.PI*2);c.fill()
for(let i=0;i<11;i++)rect(700,361+i*7,170,1+i*.36,'#ffb064')
for(let k=0;k<3;k++){
 const col=['#9d547b','#633e72','#2a234f'][k]
 for(let x=-5;x<1280;){
 const w=10+rnd()*31,y=466-(.1+Math.min(1,Math.abs(x-785)/375))*(18+rnd()*rnd()*185)*(1-k*.13)
 rect(x,y,w,480-y,col)
 if(rnd()<.42){rect(x+w*.22,y-8,w*.5,9,col);rect(x+w*.67,y-27,1,26,col)}
 for(let i=x+3;i<x+w-3;i+=5)for(let j=y+5;j<470;j+=7)if(rnd()<.32)rect(i,j,2,2,rnd()<.48?'#fdb67c93':'#dcb5fc73')
 x+=w-1
 }}
gradient(477,243,'#c56d92','#503872','#191933')
for(let i=0;i<5500;i++){
 const y=rnd(),x=rnd()*1280
 rect(x,478+y*243,2+rnd()*y*43,.6+rnd()*1.8,Math.abs(x-780)<rnd()*(48+140*y)?'#ffd09c7a':rnd()<.5?'#ffabd522':'#251e5044')
}
function palm(x,y,s){
 c.save();c.translate(x,y);c.scale(s,s);c.fillStyle='#171630'
 c.beginPath();c.moveTo(6,0);c.quadraticCurveTo(-52,157,-63,500);c.lineTo(-98,500);c.quadraticCurveTo(-64,122,-6,0);c.fill()
 for(let n=0;n<12;n++){
 c.save();c.rotate(n*.52);const len=95+rnd()*100
 for(let j=0;j<len;j+=3){
 const f=j/len,a=32*Math.sin(Math.PI*f)+3
 c.save();c.translate(j,f*f*66);c.rotate(.7*f)
 rect(0,-2,5,4,'#171630')
 for(const d of [-1,1]){c.beginPath();c.moveTo(0,0);c.lineTo(22,a*d*rnd()+d*8);c.lineTo(6,0);c.fill()}
 c.restore()
 }
 c.restore()
 }
 c.restore()
}
palm(1165,270,1.3);palm(1032,442,.78);palm(64,365,1)
const apps=[
 ['home','Рабочий стол','Desktop','#eeb470','M3 11 12 3 21 11V21H15V14H9V21H3Z'],
 ['academy','Уроки','Lessons','#92dfc5','M2 5Q7 3 12 6Q17 3 22 5V20Q17 18 12 21Q7 18 2 20ZM12 6V21'],
 ['code','Редактор','Studio','#60b6fa','M8 6 2 12 8 18M16 6 22 12 16 18M14 4 10 20'],
 ['folder','Проекты','Projects','#ffbf62','M2 6V4H9L12 7H22V20H2ZM2 10H22'],
 ['tests','Testing','Testing','#98e4c6','M3 12 9 18 21 5'],
 ['board','Канбан','Board','#5ad8ac','M3 4H21V20H3ZM8 9V15M12 9V12M16 9V17'],
 ['team','Команда','Team','#bf9cff','M3 4H21V17H11L5 21V17H3ZM7 9H17M7 12H13'],
 ['ai','Наставник','Mentor','#f580ab','M12 2Q12 12 22 12Q12 12 12 22Q12 12 2 12Q12 12 12 2Z'],
 ['termBtn','Терминал','Terminal','#8993ae','M4 5 11 12 4 19M12 19H21'],
 ['git','Git','Git','#ff886b','M6 7V17M6 15Q18 15 18 7M3 5a3 3 0 1 0 6 0a3 3 0 1 0 -6 0M3 19a3 3 0 1 0 6 0a3 3 0 1 0 -6 0M15 5a3 3 0 1 0 6 0a3 3 0 1 0 -6 0'],
 ['radio','Музыка','Music','#ff7b99','M10 17V6L21 3V15M10 10L21 7M10 17a4 3 0 1 0 -8 0a4 3 0 1 0 8 0M21 15a4 3 0 1 0 -8 0a4 3 0 1 0 8 0']
]
let mode=2
async function launch(id){
 document.dispatchEvent(new CustomEvent('courseApp',{detail:id}))
 $('#testing').hidden=true
 dock.classList.remove('up')
 document.activeElement?.blur()
 home.hidden=id!=='home'
 if(id==='home')return
 if(id==='academy')return
 if(!$('#work').hidden)$('#return').click()
 $('section').hidden=true
 if(id==='code'){explorer();active?.focus();return}
 if(id==='radio'){$('section').hidden=false;$('section').scrollIntoView();return}
 if((id==='termBtn'||id==='git')&&root()<0){
 if(!folders.size){try{await mount(await desk('folder'))}catch(e){report(e);return}if(!folders.size)return}
 $('#roots').value=folders.keys().next().value;changeRoot()
 }
 $('#'+id).click()
}
function render(){
 for(const parent of [$('#launchers'),dock]){
 parent.replaceChildren()
 for(const [id,ru,eng,col,path] of apps){
 if(id==='home'&&parent!==dock)continue
 const b=button(parent,'',()=>launch(id))
 b.dataset.app=id;b.style.setProperty('--tone',col)
 b.innerHTML='<svg viewBox="0 0 24 24"><path d="'+path+'"/></svg><span>'+(en?eng:ru)+'</span>'
 }}
 $('#status span').textContent=(en?['Studio shift  /  Daily meeting','Apprenticeship  /  JavaScript','Personal workspace']:['Смена в студии  /  Дейлик','Стажировка  /  JavaScript','Своя мастерская'])[mode]
 $('#status button').textContent=en?'RU':'EN'
 $('#hint').textContent=en?'Move to the bottom edge for apps':'Подведи курсор к нижнему краю для выбора приложения'
 tick()
}
function tick(){
 const d=new Date()
 $('#clock div').textContent=d.toTimeString().slice(0,5)
 $('#clock span').textContent=d.toLocaleDateString(en?'en-US':'ru-RU',{weekday:'long',day:'numeric',month:'long'})
}
setInterval(tick,15000)
on('#status button',()=>$('#lang').click())
$('#lang').addEventListener('click',render)
$('header b').onclick=()=>launch('home')
document.addEventListener('mousemove',e=>{
 if(e.buttons||drag)return
 if(e.clientY>=innerHeight-16)dock.classList.add('up')
 else if(e.clientY<innerHeight-108)dock.classList.remove('up')
},true)
desk('mode').then(o=>{mode=o.mode;en=o.english;render();document.dispatchEvent(new CustomEvent('courseReady',{detail:mode}))})
})()

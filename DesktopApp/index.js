const {embedded,make,tools}=require('./screens')
const {app,BrowserWindow,ipcMain,dialog,session}=require('electron')
const path=require('node:path'),fs=require('node:fs'),http=require('node:http')
const demo=path.resolve(__dirname,'../Projects/FirstDay')
let main,web,server,preview
const files=new Map()
function register(p){const id=files.size;const value=fs.readFileSync(p,'utf8');if(value.includes("\0"))throw Error("Binary file");files.set(id,{p,value});return {id,name:path.basename(p),value}}
function browse(url=preview){
 const u=new URL(url)
 if(!['http:','https:'].includes(u.protocol))return
 if(!web||web.isDestroyed()){
 web=make(0,{width:1060,height:760,webPreferences:{partition:'persist:surf',sandbox:true,nodeIntegration:false,contextIsolation:true}})
 const c=web.webContents
 c.session.setPermissionRequestHandler((wc,p,cb)=>cb(false))
 c.setWindowOpenHandler(()=>({action:'deny'}))
 c.on('will-navigate',(e,url)=>{if(!/^https?:/.test(url))e.preventDefault()})
 c.on('before-input-event',(_,e)=>{if(e.type==='keyDown'&&e.key==='F12')c.toggleDevTools()})
 }
 if(!embedded)web.show();web.loadURL(u.href).catch(console.error)
}
if(!embedded&&!app.requestSingleInstanceLock()){app.quit()}else{
app.on('second-instance',(_,args)=>{if(args.includes('--preview'))browse();else{main?.show();main?.focus()}})
app.whenReady().then(()=>{
 const names=['index.html','style.css','app.js']
 server=http.createServer((req,res)=>{
 let name=req.url.split('?')[0].slice(1)||names[0]
 if(!names.includes(name)){res.writeHead(404);return res.end()}
 res.setHeader('Content-Type',(['text/html','text/css','text/javascript'])[names.indexOf(name)]+'; charset=utf-8')
 res.end(fs.readFileSync(path.join(demo,name)))
 }).listen(0,'127.0.0.1',()=>{preview='http://127.0.0.1:'+server.address().port;if(embedded||process.argv.includes('--preview'))browse()})
 main=make(1,{width:1210,height:790,minWidth:900,minHeight:580,backgroundColor:'#221f22',webPreferences:{preload:path.join(__dirname,'bridge.js'),sandbox:true,contextIsolation:true,nodeIntegration:false}})
 main.webContents.on('will-navigate',e=>e.preventDefault())
 main.webContents.setWindowOpenHandler(()=>({action:'deny'}))
 main.webContents.on('will-frame-navigate',(e,d)=>{if(!d.isMainFrame)e.preventDefault()})
 const workspace=require('./workspace')(main,register)
 ipcMain.handle('desk',async(e,op,id,value)=>{
 if(e.sender!==main.webContents||e.senderFrame!==main.webContents.mainFrame)return
 if(op==='mode')return {mode:Number(process.argv.find(a=>a.startsWith('--mode='))?.split('=')[1]||2),english:process.argv.includes('--english')}
 if(op==='exercise')return require('./lesson-runner.cjs')(id,value)
 if(op==='tests')return require('./checks.cjs')(id,value,preview)
 if(op==='mentor')return require('./mentor.cjs')(id)
 if(op==='reward'&&embedded){process.stdout.write('LLHP');return}
 if(['unmount','folder','list','read','git','start','size','input'].includes(op))return workspace(op,id,value)
 if(op==='demo')return names.map(n=>register(path.join(demo,n)))
 if(op==='open'){
 const r=await dialog.showOpenDialog({properties:['openFile','multiSelections'],filters:[{name:'Code',extensions:'js jsx ts tsx css html json md py cpp h java cs txt'.split(' ')}]})
 return r.filePaths.filter(p=>fs.statSync(p).size<2000000).map(register)
 }
 if(op==='save'&&files.has(id)){const f=files.get(id);if(fs.lstatSync(f.p).isSymbolicLink()||fs.readFileSync(f.p,"utf8")!==f.value)throw Error("File changed on disk");fs.writeFileSync(f.p,value);f.value=value;return true}
 if(op==='web'){browse(id||preview);if(embedded)process.stdout.write('LLHW')}
 if(op==='dev'&&embedded)return tools()
 if(op==='dev'&&web&&!web.isDestroyed())web.webContents.toggleDevTools()
 })
 main.loadFile('desk.html')
 main.on('closed',()=>{server.close();if(web&&!web.isDestroyed())web.close()})
})
app.on('window-all-closed',()=>app.quit())
if(process.argv.includes('--smoke'))app.whenReady().then(()=>setTimeout(async()=>{
try{
console.log(await main.webContents.executeJavaScript("document.querySelector('#run').click(); document.querySelector('#files').innerText"))
await new Promise(r=>setTimeout(r,1400))
console.log(await web.webContents.executeJavaScript("document.querySelector('button').click();document.body.innerText"))
web.webContents.openDevTools()
await new Promise(r=>setTimeout(r,1400))
console.log("devtools",web.webContents.isDevToolsOpened())
console.log("editor",await main.webContents.executeJavaScript("editor.getValue().slice(0,40)"))
console.log("wav playback",await main.webContents.executeJavaScript(`(async()=>{
const buf=new ArrayBuffer(1644),d=new DataView(buf);
for(const [offset,text] of [[0,'RIFF'],[8,'WAVEfmt '],[36,'data']])for(let n=0;n<text.length;n++)d.setUint8(offset+n,text.charCodeAt(n));
for(const [offset,x] of [[4,1636],[16,16],[20,65537],[24,8000],[28,16000],[32,1048578],[40,1600]])d.setUint32(offset,x,true);
tracks=[new File([buf],"Local test.wav",{type:"audio/wav"})];audio.muted=true;
return new Promise(done=>{audio.onended=()=>done(audio.currentTime);audio.onerror=()=>done("error");play()})
})()`))
console.log("audio",await main.webContents.executeJavaScript("audio.canPlayType('audio/mpeg')"))
if(process.argv.includes('--online')){
web.webContents.closeDevTools();await new Promise(r=>setTimeout(r,1500));await web.loadURL('https://www.youtube.com/').catch(console.error)
console.log('Page',web.getTitle());await new Promise(r=>setTimeout(r,2500))
}
}finally{web?.close();setTimeout(()=>main.close(),700)}
},4200))

}

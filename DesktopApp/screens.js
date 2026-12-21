// Private pipes inherited from Unity. Only the trusted desktop receives preload.
const {app,BrowserWindow,clipboard}=require('electron')
const readline=require('node:readline')
const embedded=process.argv.includes('--studio')
const views=[],width=1280,height=720
const pending=new Set()
let wantsTV=false,active=-1,dev,blocked=false
if(embedded){
 app.commandLine.appendSwitch('force-device-scale-factor','1')
 app.commandLine.appendSwitch('autoplay-policy','no-user-gesture-required')
 app.disableHardwareAcceleration()
 app.setPath('userData',require('path').join(app.getPath('userData'),'Studio'))
 app.dock?.hide()
 const lines=readline.createInterface({input:process.stdin})
 lines.on('close',()=>app.quit())
 lines.on('line',line=>{
 try{
 const e=JSON.parse(line),c=views[e.id]?.webContents
 if(e.type==='phone'){
 const send=text=>{
 const body=Buffer.from(text,'utf8').subarray(0,65535)
 const header=Buffer.from('LLHM00');header.writeUInt16LE(body.length,4)
 process.stdout.write(Buffer.concat([header,body]))
 }
 require('./mentor.cjs')(Buffer.from(e.key,'base64').toString('utf8')).then(send,err=>send(err.message))
 return
 }
 if(e.type==='tvOn'){
 wantsTV=true
 app.whenReady().then(()=>{if(wantsTV)television()}).catch(console.error)
 return
 }
 if(e.type==='tvOff'){
 wantsTV=false
 const tv=views[3]
 if(tv){views[3]=undefined;pending.delete(tv.webContents);tv.destroy()}
 return
 }
 if(e.type==='quit')return app.quit()
 if(e.type==='focus'){
 active=e.id
 for(const [i,w] of views.entries())if(w)w.webContents.setFrameRate(i===active?24:4)
 c?.focus();return
 }
 if(!c||c.isDestroyed())return
 if(e.id===3){
 if(e.type==='google')return tvPage(c)
 if(e.type==='reload')return c.reload()
 if(e.type==='back'){if(c.navigationHistory.canGoBack())c.navigationHistory.goBack();return}
 }
 if(e.type==='dev')return tools()
 if(e.type==='reload')return views[0].webContents.reload()
 if(e.type==='back')return views[0].webContents.navigationHistory.goBack()
 if(e.type==='utf8'){e.key=Buffer.from(e.key,'base64').toString('utf8');e.type='text'}
 if(e.type==='text')return c.insertText(e.key).catch(console.error)
 if(e.id===1&&e.type==='interrupt')return c.executeJavaScript("interrupt()").catch(console.error)
 if(e.type==='save'&&e.id===1)return c.executeJavaScript('save()').catch(console.error)
 if(['copy','cut','paste','selectAll','undo','redo'].includes(e.type))return c[e.type]()
 const modifiers=(e.mods||'').split(' ').filter(Boolean)
 if(e.type==='key'){
 c.sendInputEvent({type:'keyDown',keyCode:e.key,modifiers})
 if(e.key==='Enter')c.sendInputEvent({type:'char',keyCode:'\r',modifiers})
 c.sendInputEvent({type:'keyUp',keyCode:e.key,modifiers})
 }else if(e.type==='mouseWheel')c.sendInputEvent({type:e.type,x:e.x,y:e.y,deltaY:e.dy,deltaX:0,modifiers,canScroll:true})
 else c.sendInputEvent({type:e.type,x:e.x,y:e.y,button:e.button||'left',clickCount:e.count||1,modifiers})
 }catch(err){console.error(err.message)}
 })
 process.stdout.on('drain',()=>{blocked=false;const next=pending.values().next().value;if(next){pending.delete(next);if(!next.isDestroyed())next.invalidate()}})
}
function make(id,options){
 if(!embedded)return new BrowserWindow(options)
 const w=views[id]=new BrowserWindow({...options,width,height,useContentSize:true,show:false,frame:false,webPreferences:{...options.webPreferences,offscreen:true,backgroundThrottling:false}})
 const c=w.webContents
 c.setFrameRate(10)
 c.on('paint',(_,rect,image)=>{
 if(blocked){pending.add(c);return}
 if(image.getSize().width!==width||image.getSize().height!==height)image=image.resize({width,height})
 const raw=image.toBitmap()
 if(raw.length!==width*height*4)return
 process.stdout.write(Buffer.from('LLH'+id))
 blocked=!process.stdout.write(raw)
 })
 return w
}
function tools(){
 const c=views[0]?.webContents
 if(!c)return
 if(c.isDevToolsOpened()){c.closeDevTools();process.stdout.write('LLHB');return}
 if(!dev||dev.isDestroyed())dev=make(2,{webPreferences:{sandbox:true}})
 c.setDevToolsWebContents(dev.webContents)
 c.openDevTools({mode:'detach',activate:false})
 process.stdout.write('LLHD')
}
module.exports={embedded,make,tools}

function tvPage(c,url='https://www.google.com/'){
 c.loadURL(url).catch(err=>{
 if(c.isDestroyed()||err.code==='ERR_ABORTED')return
 c.loadURL('data:text/html;charset=utf-8,'+encodeURIComponent('<body style="background:#161628;color:#fff;font:32px system-ui;text-align:center;padding:20vh"><h2>Localhost TV</h2>Google недоступен. Проверь подключение и нажми Google.<br>Check your connection and press Google.</body>')).catch(()=>{})
 })
}
function television(){
 if(views[3])return
 const w=make(3,{backgroundColor:'#161628',webPreferences:{partition:'persist:television',sandbox:true,contextIsolation:true,nodeIntegration:false}})
 const c=w.webContents
 c.session.setPermissionRequestHandler((_,__,reply)=>reply(false))
 c.session.setPermissionCheckHandler(()=>false)
 if(!c.session.listenerCount('will-download'))c.session.on('will-download',e=>e.preventDefault())
 c.on('will-navigate',(e,url)=>{if(!/^https?:/.test(url))e.preventDefault()})
 c.setWindowOpenHandler(({url})=>{if(/^https?:/.test(url))tvPage(c,url);return {action:'deny'}})
 if(active===3){c.setFrameRate(24);c.focus()}
 c.on('did-finish-load',()=>{if(!c.isDestroyed())c.invalidate()})
 tvPage(c)
}

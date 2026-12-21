const {BrowserWindow}=require('electron')
const {randomUUID}=require('node:crypto')
async function probe(id){
 const button=()=>document.querySelector('main button')||document.querySelector('button')
 const read=()=>button()?.textContent.match(/\d+/)?.[0]
 const ready=()=>button()&&!button().disabled&&read()!=null
 const begin=performance.now()
 if(id!=='load'&&ready())button().click()
 const expected=id==='load'?12:id===2?12:13
 while(performance.now()-begin<2500){
  if(ready()&&(id==='load'||Number(read())===expected))break
  await new Promise(resolve=>setTimeout(resolve,30))
 }
 const b=button()
 return {actual:read()??'—',expected,reason:!b?'missing':b.disabled?'disabled':read()==null?'number':Number(read())!==expected?'count':''}
}
module.exports=async function run(kind,args,preview){
 const rows=[]
 async function step(name,fn){
 const start=Date.now()
 try{
 const r=await fn()
 rows.push({name,...r,ms:Date.now()-start})
 return !r.reason
 }catch(e){rows.push({name,reason:'error',actual:e.cause?.code||e.message,ms:Date.now()-start});return false}
 }
 if(kind==='api'){
 await step('http',async()=>{
 const url=new URL(args.url)
 if(url.protocol!=='http:'||!['localhost','127.0.0.1','[::1]'].includes(url.hostname)||url.username||url.password)throw Error('HTTP localhost only')
 const res=await fetch(url,{redirect:'manual',signal:AbortSignal.timeout(6000)})
 const actual=res.status,expected=Number(args.status)
 rows.push({name:'type',actual:res.headers.get('content-type')||'—',ms:0})
 await res.body?.cancel()
 return {actual,expected,reason:actual===expected?'':'status'}
 })
 return rows
 }
 if(!['like','a11y','storage','all'].includes(kind)||!preview)throw Error('FirstDay unavailable')
 // Every run has its own temporary storage and never navigates the player's browser.
 const w=new BrowserWindow({show:false,webPreferences:{partition:'qa-'+randomUUID(),sandbox:true,contextIsolation:true,nodeIntegration:false,backgroundThrottling:false}})
 const c=w.webContents
 c.setWindowOpenHandler(()=>({action:'deny'}))
 c.session.setPermissionRequestHandler((_,__,cb)=>cb(false))
 c.session.on('will-download',e=>e.preventDefault())
 c.session.webRequest.onBeforeRequest((d,cb)=>cb({cancel:!d.url.startsWith(preview+'/')}))
 c.on('will-navigate',e=>e.preventDefault())
 const evaluate=code=>c.executeJavaScriptInIsolatedWorld(101,[{code}])
 const click=id=>step(id==='load'?id:'click'+id,()=>evaluate('('+probe.toString()+')('+JSON.stringify(id)+')'))
 const load=()=>w.loadURL(preview+'/')
 const timeout=setTimeout(()=>{if(!w.isDestroyed())w.destroy()},18000)
 try{
 await load()
 if(kind==='like'||kind==='all'){
 if(await click('load'))for(let i=1;i<=3;i++)if(!await click(i))break
 }
 if(kind==='a11y'||kind==='all'){
 await step('label',()=>evaluate(`(()=>{
 const b=document.querySelector('main button,button')
 const name=b?.getAttribute('aria-label')?.trim()||document.getElementById(b?.getAttribute('aria-labelledby'))?.textContent.trim()||b?.textContent.trim()
 return {actual:name||'—',reason:/[a-zа-яё]/i.test(name||'')?'':'label'}
 })()`))
 await step('focus',()=>evaluate(`(()=>{
 const b=document.querySelector('main button,button')
 b?.focus()
 const actual=!!b&&document.activeElement===b&&b.tabIndex>=0
 return {actual:String(actual),expected:'true',reason:actual?'':'focus'}
 })()`))
 }
 if(kind==='storage'||kind==='all'){
 if(kind==='storage'&&(!await click('load')||!await click(1)))return rows
 await step('storage',async()=>{
 const get=()=>evaluate("document.querySelector('main button,button')?.textContent.trim()")
 const expected=await get()
 if(!expected?.includes('13'))return {expected:13,actual:expected,reason:'count'}
 await load()
 const actual=await get()
 return {expected,actual,reason:actual===expected?'':'storage'}
 })
 }
 }catch(e){rows.push({name:'load',reason:'error',actual:e.message,ms:0})}
 finally{clearTimeout(timeout);if(!w.isDestroyed())w.destroy()}
 return rows
}

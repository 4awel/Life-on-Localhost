const {BrowserWindow}=require('electron')
const {randomUUID}=require('node:crypto')
let active=false
module.exports=async function run(source,inputs){
 if(active||typeof source!=='string'||source.length>12000||!Array.isArray(inputs)||inputs.length>10)throw Error('Invalid exercise')
 const w=new BrowserWindow({show:false,webPreferences:{partition:'lesson-'+randomUUID(),sandbox:true,contextIsolation:true,nodeIntegration:false,backgroundThrottling:false}})
 active=true
 try{
 const c=w.webContents
 c.setWindowOpenHandler(()=>({action:'deny'}))
 c.session.setPermissionRequestHandler((_,__,done)=>done(false))
 c.session.webRequest.onBeforeRequest((d,cb)=>cb({cancel:!d.url.startsWith('data:')&&!d.url.startsWith('blob:')}))
 await w.loadURL('data:text/html,'+encodeURIComponent('<meta http-equiv="Content-Security-Policy" content="default-src \'none\'; worker-src blob:">'))
 // Learner code runs only in a disposable web worker, away from the editor bridge.
 function evaluate(program){
 return new Promise(resolve=>{
 const url=URL.createObjectURL(new Blob([program],{type:'text/javascript'}))
 const work=new Worker(url)
 function finish(result){clearTimeout(timer);work.terminate();URL.revokeObjectURL(url);resolve(result)}
 const timer=setTimeout(()=>finish({error:'Timeout · 2 s'}),2000)
 work.onmessage=e=>finish(e.data)
 work.onerror=e=>finish({error:e.message+' · L'+e.lineno})
 })
 }
 const program=source+'\n;try{postMessage({values:'+JSON.stringify(inputs)+'.map(args=>{const value=solve(...args);return String(JSON.stringify(value)).slice(0,120)})})}catch(e){postMessage({error:String(e)})}'
 return await c.executeJavaScript('('+evaluate.toString()+')('+JSON.stringify(program)+')')
 }finally{active=false;w.destroy()}
}

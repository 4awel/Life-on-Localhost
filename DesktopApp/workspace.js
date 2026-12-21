const fs=require('node:fs'),path=require('node:path'),os=require('node:os')
const exec=require('node:util').promisify(require('node:child_process').execFile)
const {dialog,app}=require('electron')
module.exports=function workspace(win,register){
 const folders=[],shells=new Map()
 function add(folder){
  const root=fs.realpathSync(folder)
  if(!folders.includes(root))folders.push(root)
  return {id:folders.indexOf(root),name:path.basename(root),root}
 }
 function resolve(root,name){
  const full=path.resolve(root,name)
  if(!full.startsWith(root+path.sep)&&full!==root)throw Error('Outside workspace')
  if(fs.realpathSync(full)!==full)throw Error('Symbolic link')
  return full
 }
 function output(id,data){if(!win.isDestroyed())win.webContents.send('out',id,data)}
 function stop(){for(const sh of shells.values())try{sh.kill()}catch{}}
 app.on('before-quit',stop);win.on('closed',stop)
 return async(op,id,arg)=>{
  if(op==='folder'){
   const r=await dialog.showOpenDialog({properties:['openDirectory','multiSelections']})
   return r.filePaths.map(add)
  }
  const ptyOp=['start','input','size'].includes(op)
  if(ptyOp&&!/^\d+:\d+$/.test(id))throw Error('Invalid terminal')
  const cwd=folders[ptyOp?id.split(':')[0]:id]
  if(!cwd)throw Error('Select a folder')
  if(op==='unmount'){
   if(!Number.isInteger(id))throw Error('Invalid folder')
   for(const [key,term] of shells)if(key.startsWith(id+':'))term.kill()
   folders[id]=null
   return true
  }
  if(op==='list'){
   return fs.readdirSync(resolve(cwd,arg),{withFileTypes:true}).filter(x=>!['.git','node_modules','.DS_Store'].includes(x.name)&&(x.isFile()||x.isDirectory())).map(x=>({name:x.name,dir:x.isDirectory()})).sort((a,b)=>Number(b.dir)-Number(a.dir)||a.name.localeCompare(b.name))
  }
  if(op==='read'){
   const p=resolve(cwd,arg)
   if(!fs.statSync(p).isFile()||fs.statSync(p).size>2e6)throw Error('Only text files up to 2 MB')
   return register(p)
  }
  if(op==='git'){
   if(!fs.existsSync(path.join(cwd,'.git')))return 'No .git here · open repository root'
   const args=arg==='diff'?['diff','--no-ext-diff','--no-textconv','--stat']:['status','-sb']
   return (await exec('git',['--no-optional-locks','-c','core.fsmonitor=false',...args],{cwd,timeout:10000})).stdout
  }
  const sh=shells.get(id)
  if(op==='start'&&!sh){
   const pty=require('node-pty'),windows=process.platform==='win32'
   const env={...process.env,TERM:'xterm-256color',COLORTERM:'truecolor'}
   delete env.ELECTRON_RUN_AS_NODE
   if(!windows){
    const base=path.join(os.homedir(),'.nvm/versions/node')
    const bins=fs.existsSync(base)?fs.readdirSync(base).filter(x=>/^v\d/.test(x)).sort((a,b)=>b.localeCompare(a,undefined,{numeric:true})).map(x=>path.join(base,x,'bin')):[]
    env.PATH=[env.PATH,'/opt/homebrew/bin','/usr/local/bin',...bins].join(':')
   }
   const term=pty.spawn(windows?'powershell.exe':env.SHELL||'/bin/zsh',windows?['-NoLogo']:['-il'],{cwd,env,name:'xterm-256color',cols:arg.cols,rows:arg.rows})
   shells.set(id,term)
   term.onData(data=>output(id,data))
   term.onExit(()=>{shells.delete(id);output(id,null)})
  }
  if(op==='input')sh?.write(arg)
  if(op==='size'&&sh)sh.resize(arg.cols,arg.rows)
 }
}
